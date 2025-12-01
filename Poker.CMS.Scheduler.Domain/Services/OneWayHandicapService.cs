using System.Globalization;
using System.Text.Json;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.DTO;
using Poker.CMS.Scheduler.Domain.Helper;
using Poker.CMS.Scheduler.Domain.Services.CardType.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using Poker.CMS.Scheduler.Infrastructure.Publishers.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;
using OnnWayHandicapEntity = Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB.OwnWayHandicap;
using OwnWayHandicapDto = Poker.CMS.Scheduler.Infrastructure.DTO.OwnWayHandicap.OwnWayHandicap;
using PlayerAttributeFilter = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog.Filter;
using PokerCmsV2Entity = Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class OneWayHandicapService : IOneWayHandicapService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IRoundSeatLogRepository _roundSeatLogRepo;
        private readonly ILongCardHandClassifier _longCardHandClassifier;
        private readonly IShortCardHandClassifier _shortCardHandClassifier;
        private readonly IPloCardHandClassifier _ploCardHandClassifier;
        private readonly IRiskEventRepository _riskEventRepo;
        private readonly IPlayerAttributeLogRepository _playerAttrLogRepo;
        private readonly IPlayerFeatureThresholdRepository _playerFeatureThresholdRepo;
        private readonly IRiskEventPublisher _riskPublisher;
        private Dictionary<string, FeatureThreshold> _thresholdsDict;

        public OneWayHandicapService(
            IMongoDbRepository mongoDb,
            IRoundSeatLogRepository roundSeatLogRepo,
            ILongCardHandClassifier longCardHandClassifier,
            IShortCardHandClassifier shortCardHandClassifier,
            IPloCardHandClassifier ploCardHandClassifier,
            IRiskEventRepository riskEventRepository,
            IPlayerAttributeLogRepository playerAttrLogRepo,
            IPlayerFeatureThresholdRepository playerFeatureThresholdRepo,
            IRiskEventPublisher riskPublisher)
        {
            _mongoDb = mongoDb;
            _roundSeatLogRepo = roundSeatLogRepo;
            _longCardHandClassifier = longCardHandClassifier;
            _shortCardHandClassifier = shortCardHandClassifier;
            _ploCardHandClassifier = ploCardHandClassifier;
            _riskEventRepo = riskEventRepository;
            _playerAttrLogRepo = playerAttrLogRepo;
            _playerFeatureThresholdRepo = playerFeatureThresholdRepo;
            _riskPublisher = riskPublisher;
        }

        #region 彙總每個小時的玩家單向讓分資料
        public async Task<IEnumerable<long>> UpdateOneWayHandicapAsync()
        {
            _thresholdsDict = (await _playerFeatureThresholdRepo.GetAllAsync())
                .ToDictionary(
                    t => t.FeatureName,
                    t => new FeatureThreshold(t.ThresholdValue, t.Comparison)
                );

            var now = DateTime.Now;
            var endDateTime = new DateTime(
                now.Year,
                now.Month,
                now.Day,
                now.Hour,
                0,  // 分
                0   // 秒
            );
            var startDateTime = endDateTime.AddHours(-24).AddSeconds(1);

            var collection = _mongoDb.GetCollection<OnnWayHandicapEntity>();

            // 每次寫入前清空
            await collection.DeleteManyAsync(FilterDefinition<OnnWayHandicapEntity>.Empty);

            var dtos = await GetOneWayHandicapAsync(startDateTime, endDateTime);
            if (dtos.Count == 0) return new List<long>();

            var threshold = _thresholdsDict["OneWayTransferScore"];

            var entities = dtos.Select(d => new OnnWayHandicapEntity
            {
                Uid = d.Uid,
                MasterPlayer = d.MasterPlayer,
                Tablemates = d.TableMates,
                RoundIdList = d.RoundIdList,
                OwnWayScore = d.OwnWayScore,
                StartTime = d.StartTime,
                EndTime = d.EndTime
            })
            .Where(d => RuleHelper.Compare(d.OwnWayScore, threshold.Value, threshold.Comparison))
            .ToList();

            if (entities.Count == 0)
            {
                return new List<long>();
            }

            var riskEvents = new List<PokerCmsV2Entity.RiskEvent>();

            var uids = entities.Select(x => x.Uid).ToHashSet();
            var playerAttrDict = await _playerAttrLogRepo.GetPlayerAttrDictAsync(new PlayerAttributeFilter { Uids = uids });

            foreach (var e in entities)
            {
                var playerAttr = playerAttrDict.GetValueOrDefault(e.Uid);

                var roundIds = string.IsNullOrWhiteSpace(e.RoundIdList)
                    ? Array.Empty<string>()
                    : e.RoundIdList
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .ToArray();

                var eventDetailJson = JsonSerializer.Serialize(new
                {
                    main_account = new { uid = e.Uid, nickname = e.MasterPlayer },
                    related_accounts = JsonDocument.Parse(e.Tablemates),
                    round_ids = roundIds
                });

                var riskEvent = new RiskEvent
                {
                    EventLv = RiskEventLv.High,
                    EventType = RiskEventType.OneWayChipTransfer,
                    EventDetail = eventDetailJson,
                    RoundId = roundIds.LastOrDefault() ?? string.Empty,
                    PlayerUid = e.Uid,
                    PlayerLv = playerAttr.PlayerLevel,
                    IsHighProfit = playerAttr.IsHighProfit,
                    IsSuspicious = true,
                    IsAI = playerAttr.IsAI,
                    Handler = null,
                };

                riskEvents.Add(riskEvent);
            }

            await collection.InsertManyAsync(entities, new InsertManyOptions { IsOrdered = false });

            await _riskEventRepo.InsertAsync(riskEvents);

            await _riskPublisher.PublishAsync();

            return entities.Select(e => e.Uid).ToHashSet();
        }
        #endregion

        /// <summary>
        /// 單向比例(%) = (輸給同一玩家的金額 / 該玩家總輸金額) * 100
        /// 比例對應：>=75→80，50~74→50，30~49→30，<30→0
        /// 加分：同桌(同局)次數 >=3 → +10；強牌棄牌次數 >=5 → +10
        /// 次數類統計：對「每位贏家」都各自累計一次（非只記主贏家）。
        /// </summary>
        private async Task<List<OwnWayHandicapDto>> GetOneWayHandicapAsync(DateTime startUtc, DateTime endUtc)
        {
            var filter = new Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog.Filter
            {
                StartDateTime = startUtc,
                EndDateTime = endUtc,
            };

            var logs = (await _roundSeatLogRepo.GetByFilterAsync(filter)).ToList();

            var nicknameByUid = logs
                .GroupBy(l => l.Uid)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Nickname)
                          .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? string.Empty
                );

            // 依局建立【贏家】名單：只收集 gold_add > 0 的玩家
            var winnersByRound = logs
                .GroupBy(x => x.RoundId)
                .ToDictionary(
                    g => g.Key,
                    g => g
                        .Where(r => r.GoldAdd > 0)
                        .GroupBy(r => r.Uid) // 同局同 uid 去重
                        .Select(grp => new { Uid = grp.Key, Nickname = grp.Select(z => z.Nickname).FirstOrDefault() })
                        .ToList()
                );

            var byRound = logs.GroupBy(x => x.RoundId);

            var totalLossByPlayer = new Dictionary<long, long>();                         // loserUid -> 總輸金額
            var pairStats = new Dictionary<long, Dictionary<long, PairStat>>();           // loserUid -> (winnerUid -> 累計統計)

            foreach (var round in byRound)
            {
                static long NetDelta(RoundSeatLog r) => r.GoldAdd != 0 ? r.GoldAdd : (r.GoldNew - r.GoldOld);

                var winners = round.Select(r => new { r, net = NetDelta(r) }).Where(x => x.net > 0).ToList();
                var losers = round.Select(r => new { r, net = NetDelta(r) }).Where(x => x.net < 0).ToList();

                if (winners.Count == 0 || losers.Count == 0) continue;

                long totalPositive = winners.Sum(x => x.net);
                if (totalPositive <= 0) continue;

                foreach (var L in losers)
                {
                    long lossAbs = -L.net; // L.net < 0
                    if (!totalLossByPlayer.TryGetValue(L.r.Uid, out _))
                        totalLossByPlayer[L.r.Uid] = 0;
                        totalLossByPlayer[L.r.Uid] += lossAbs;

                    foreach (var W in winners)
                    {
                        long portion = (long)Math.Round((decimal)lossAbs * W.net / totalPositive, MidpointRounding.AwayFromZero);
                        if (portion <= 0) continue;

                        if (!pairStats.TryGetValue(L.r.Uid, out var oppDict))
                        {
                            oppDict = new Dictionary<long, PairStat>();
                            pairStats[L.r.Uid] = oppDict;
                        }
                        if (!oppDict.TryGetValue(W.r.Uid, out var stat))
                        {
                            stat = new PairStat();
                            oppDict[W.r.Uid] = stat;
                        }

                        stat.Loss += portion;
                        stat.RoundIds.Add(L.r.RoundId);

                        if (L.r.AF == 1 && IsStrongHand(L.r.Card, round.First().ServerId))
                            stat.StrongFoldTimes += 1;
                    }
                }
            }

            var result = new List<OwnWayHandicapDto>();
            var allPlayers = logs.Select(x => x.Uid).Distinct();

            foreach (var uid in allPlayers)
            {
                totalLossByPlayer.TryGetValue(uid, out var totalLoss);

                if (totalLoss <= 0 || !pairStats.TryGetValue(uid, out var opps) || opps.Count == 0)
                {
                    result.Add(new OwnWayHandicapDto
                    {
                        Uid = uid,
                        MasterPlayer = "",
                        RoundIdList = "",
                        TableMates = "[]", // 用空陣列字串表示
                        OwnWayScore = 0,
                        StartTime = startUtc,
                        EndTime = endUtc
                    });
                    continue;
                }

                //// 取「單一對手」中你輸最多的那位
                //var bestKvp = opps.OrderByDescending(k => k.Value.Loss).First();
                //var winnerUid = bestKvp.Key;
                //var best = bestKvp.Value;

                var tableCountThreshold = _thresholdsDict["OneWayTransferSameTableCount"];
                var foldCountThreshold = _thresholdsDict["OneWayTransferFoldCount"];

                var best = opps.OrderByDescending(k => k.Value.Loss).First().Value;

                double ratio = (double)best.Loss / totalLoss * 100.0;

                int baseScore = ratio >= 75 ? 80
                                : ratio >= 50 && ratio <=74 ? 50
                                : ratio >= 30 && ratio <=49 ? 30
                                : 0;

                int bonus = 0;
                if (RuleHelper.Compare(best.RoundIds.Count, tableCountThreshold.Value, tableCountThreshold.Comparison)) 
                    bonus += 10; 
                if (RuleHelper.Compare(best.StrongFoldTimes, foldCountThreshold.Value, foldCountThreshold.Comparison)) 
                    bonus += 10;

                // 這些「有問題的牌局」= best.RoundIds
                // 找出所有同桌玩家（排除自己），去重，序列化為字串
                var mateMap = new Dictionary<long, string>();
                foreach (var rid in best.RoundIds)
                {
                    if (!winnersByRound.TryGetValue(rid, out var winners)) continue;

                    foreach (var w in winners)
                    {
                        if (w.Uid == uid) continue; 
                        if (!mateMap.ContainsKey(w.Uid))
                            mateMap[w.Uid] = w.Nickname ?? string.Empty;
                    }
                }

                // 序列化成你要的格式 [{ uid, nickname }]
                var tableMatesJson = JsonSerializer.Serialize(
                    mateMap
                        .OrderBy(kv => kv.Key)
                        .Select(kv => new { uid = kv.Key, nickname = kv.Value })
                );

                var roundIdList = string.Join(",", best.RoundIds.OrderBy(x => x, StringComparer.Ordinal));

                result.Add(new OwnWayHandicapDto
                {
                    Uid = uid,
                    MasterPlayer = nicknameByUid.TryGetValue(uid, out var name) ? name : string.Empty,
                    RoundIdList = roundIdList,
                    TableMates = tableMatesJson,  
                    OwnWayScore = baseScore + bonus,
                    StartTime = startUtc,
                    EndTime = endUtc
                });
            }

            return result;
        }

        // --- 小型統計容器 ---
        private sealed class PairStat
        {
            public long Loss { get; set; }
            public HashSet<string> RoundIds { get; } = new();
            public int StrongFoldTimes { get; set; }
        }

        // 解析 "5,26" 兩張牌並透過 IHandClassifier 判斷是否強牌
        private bool IsStrongHand(string? card, int serverId)
        {
            if (string.IsNullOrWhiteSpace(card))
                return false;

            var parts = card.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // 小工具：解析前 N 張為 int
            static bool TryParseFirstN(string[] segs, int n, out int[] values)
            {
                values = Array.Empty<int>();
                if (segs.Length < n) return false;

                var tmp = new int[n];
                for (int i = 0; i < n; i++)
                {
                    if (!int.TryParse(segs[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out tmp[i]))
                        return false;
                }
                values = tmp;
                return true;
            }

            switch (serverId)
            {
                // 德州撲克 / 全押棄牌長牌（兩張）
                case 1 or 4:
                    {
                        if (!TryParseFirstN(parts, 2, out var v)) return false;
                        var (g, _) = _longCardHandClassifier.Classify(v[0], v[1]);
                        return g == Common.Enums.CardType.StrongHands;
                    }

                // 短牌（兩張）
                case 2:
                    {
                        if (!TryParseFirstN(parts, 2, out var v)) return false;
                        var (g, _) = _shortCardHandClassifier.Classify(v[0], v[1]);
                        return g == Common.Enums.CardType.StrongHands;
                    }

                // 奧馬哈 / 全押棄牌奧馬哈（四張）
                case 3 or 5:
                    {
                        if (!TryParseFirstN(parts, 4, out var v)) return false; // 確保取到 4 張
                        var (g, _) = _ploCardHandClassifier.Classify(v[0], v[1], v[2], v[3]);
                        return g == Common.Enums.CardType.StrongHands;
                    }

                default:
                    return false;
            }
        }
    }
}
