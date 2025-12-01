using System.Text.Json;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.DTO;
using Poker.CMS.Scheduler.Domain.Helper;
using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using Poker.CMS.Scheduler.Infrastructure.Publishers.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;
using PlayerAiLogDto = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAiLog.PlayerAiLog;
using PlayerAiLogEntity = Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB.PlayerAiLog;
using PlayerAttributeFilter = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog.Filter;
using PokerCmsV2Entity = Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class PlayerAiLogService : IPlayerAiLogService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IRoundSeatLogRepository _roundSeatLogRepo;
        private readonly IPlayerAttributeLogRepository _playerAttrLogRepo;
        private readonly IRiskEventRepository _riskEventRepo;
        private readonly IPlayerFeatureThresholdRepository _playerFeatureThresholdRepo;
        private readonly IRiskEventPublisher _riskPublisher;
        private Dictionary<string, FeatureThreshold> _thresholdsDict;

        //// 門檻常數
        //private const decimal SecThreshold = 2m;
        //private const decimal ErrThreshold = 0.5m;

        public PlayerAiLogService(
            IMongoDbRepository mongoDb,
            IRoundSeatLogRepository roundSeatLogRepo,
            IPlayerAttributeLogRepository playerAttrLogRepo,
            IRiskEventRepository riskEventRepository,
            IPlayerFeatureThresholdRepository playerFeatureThresholdRepo,
            IRiskEventPublisher riskPublisher)
        {
            _mongoDb = mongoDb;
            _roundSeatLogRepo = roundSeatLogRepo;
            _playerAttrLogRepo = playerAttrLogRepo;
            _riskEventRepo = riskEventRepository;
            _playerFeatureThresholdRepo = playerFeatureThresholdRepo;
            _riskPublisher = riskPublisher;
        }

        /// <summary>
        /// 每次執行都清空 player_ai_log，重新統計並寫入
        /// </summary>
        public async Task UpdatePlayerAiLogAsync(DateTime startDateTime, DateTime endDateTime)
        {
            _thresholdsDict = (await _playerFeatureThresholdRepo.GetAllAsync())
                .ToDictionary(
                    t => t.FeatureName,
                    t => new FeatureThreshold(t.ThresholdValue, t.Comparison)
                );

            var secThreshold = _thresholdsDict["AiBotAvgBetSec"];
            var errThreshold = _thresholdsDict["AiBotBetErrorSec"];

            var collection = _mongoDb.GetCollection<PlayerAiLogEntity>();

            await collection.DeleteManyAsync(FilterDefinition<PlayerAiLogEntity>.Empty);

            var dtos = await GetPlayerAiLogAsync(startDateTime, endDateTime) ?? new List<PlayerAiLogDto>();

            var entities = dtos
                .Where(d => d.AverageBetSeconds >= 0m && RuleHelper.Compare(d.AverageBetSeconds, secThreshold.Value, secThreshold.Comparison)
                         && d.AverageBetDeviationSeconds >= 0m && RuleHelper.Compare(d.AverageBetDeviationSeconds, errThreshold.Value, errThreshold.Comparison))
                .Select(d => new PlayerAiLogEntity
                {
                    Uid = d.Uid,
                    MasterPlayer = d.MainPlayer,
                    TotalRounds = d.TotalRounds,
                    AverageBetSeconds = d.AverageBetSeconds,
                    AverageBetDeviationSeconds = d.AverageBetDeviationSeconds,
                    StartTime = d.StartTime,
                    EndTime = d.EndTime
                })
                .ToList();

            if (entities.Count == 0)
                return;

            var riskEvents = new List<PokerCmsV2Entity.RiskEvent>();

            var uids = entities.Select(x => x.Uid).ToHashSet();
            var playerAttrDict = await _playerAttrLogRepo.GetPlayerAttrDictAsync(new PlayerAttributeFilter { Uids = uids });

            foreach (var e in entities)
            {
                var playerAttr = playerAttrDict.GetValueOrDefault(e.Uid);

                var eventDetailJson = JsonSerializer.Serialize(new
                {
                    main_account = new { uid = e.Uid, nickname = e.MasterPlayer },
                    card_count = e.TotalRounds,
                    avg_sec = e.AverageBetSeconds
                });

                var riskEvent = new RiskEvent
                {
                    EventLv = RiskEventLv.High,
                    EventType = RiskEventType.SuspiciousBot,
                    EventDetail = eventDetailJson,
                    PlayerUid = e.Uid,
                    PlayerLv = playerAttr.PlayerLevel,
                    IsHighProfit = playerAttr.IsHighProfit,
                    IsSuspicious = playerAttr.IsSuspicious,
                    IsAI = true,
                    Handler = null,
                };

                riskEvents.Add(riskEvent);
            }

            await collection.InsertManyAsync(entities, new InsertManyOptions { IsOrdered = false });

            await _riskEventRepo.InsertAsync(riskEvents);

            await UpdatePlayerFeaturesAsync(entities);

            await _riskPublisher.PublishAsync();
        }

        /// <summary>
        /// 依玩家分組，分別以「>0 的樣本」計算 AverageBetSeconds 與 AverageBetDeviationSeconds 的平均
        /// （兩個分母獨立），不做任何門檻過濾。
        /// </summary>
        private async Task<List<PlayerAiLogDto>> GetPlayerAiLogAsync(DateTime startUtc, DateTime endUtc)
        {
            var filter = new Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog.Filter
            {
                StartDateTime = startUtc,
                EndDateTime = endUtc,
            };

            var logs = await _roundSeatLogRepo.GetByFilterAsync(filter);

            var nicknameByUid = logs
                .GroupBy(l => l.Uid)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Nickname)
                          .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? string.Empty
                );

            var result = logs
                .GroupBy(l => l.Uid)
                .Select(g =>
                {
                    // 只納入 > 0 的樣本，各自獨立計算
                    var secSamples = g.Where(x => x.AverageBetSeconds > 0).ToList();
                    var errSamples = g.Where(x => x.AverageBetDeviationSeconds > 0).ToList();

                    decimal avgSec = 0m;
                    decimal avgErr = 0m;

                    if (secSamples.Count > 0)
                        avgSec = (decimal)secSamples.Sum(x => x.AverageBetSeconds / 10000) / secSamples.Count;

                    if (errSamples.Count > 0)
                        avgErr = (decimal)errSamples.Sum(x => x.AverageBetDeviationSeconds / 10000) / errSamples.Count;

                    // 計算玩家參與過的「不重複牌局數
                    var totalRounds = g
                        .GroupBy(x => x.RoundId)
                        .Count();

                    return new PlayerAiLogDto
                    {
                        Uid = g.Key,
                        MainPlayer = nicknameByUid.TryGetValue(g.Key, out var name) ? name : string.Empty,
                        TotalRounds = totalRounds,
                        AverageBetSeconds = avgSec,
                        AverageBetDeviationSeconds = avgErr,
                        StartTime = startUtc,
                        EndTime = endUtc
                    };
                })
                .ToList();

            return result;
        }

        private async Task UpdatePlayerFeaturesAsync(List<PlayerAiLogEntity> entities)
        {
            var aiUids = entities.Select(e => e.Uid).ToHashSet();
            var bulkOps = new List<WriteModel<PlayerAttributeLog>>();
            var builder = Builders<PlayerAttributeLog>.Update;

            // 1. 對 entities 裡的玩家 IsAI = true
            foreach (var entity in entities)
            {
                var filter = Builders<PlayerAttributeLog>.Filter.Eq(x => x.Id, entity.Uid);
                var update = builder
                    .Set(x => x.IsAI, true)
                    .Set(x => x.UpdateTime, DateTime.Now)
                    .SetOnInsert(x => x.Id, entity.Uid)
                    .SetOnInsert(x => x.PlayerLevel, (int)PlayerLevel.None)
                    .SetOnInsert(x => x.IsSuspicious, false)
                    .SetOnInsert(x => x.IsHighProfit, false);

                bulkOps.Add(new UpdateOneModel<PlayerAttributeLog>(filter, update) { IsUpsert = true });
            }

            // 2. 對其他玩家 IsAI = false
            var filterOthers = aiUids.Any()
                ? Builders<PlayerAttributeLog>.Filter.Nin(x => x.Id, aiUids)
                : Builders<PlayerAttributeLog>.Filter.Empty;

            var updateOthers = builder
                .Set(x => x.IsAI, false)
                .Set(x => x.UpdateTime, DateTime.Now);

            bulkOps.Add(new UpdateManyModel<PlayerAttributeLog>(filterOthers, updateOthers));


            if (bulkOps.Any())
            {
                await _playerAttrLogRepo.BulkWriteAsync(bulkOps);
            }
        }
    }
}
