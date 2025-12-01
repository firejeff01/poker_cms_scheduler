using System.Text.Json;
using Microsoft.Extensions.Logging;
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
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSys.Interface;
using PlayerAttributeFilter = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog.Filter;
using RoundDailySummaryDto = Poker.CMS.Scheduler.Infrastructure.DTO.RoundDailySummary;
using RoundSeatLogDto = Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class AllinService : IAllinService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IPlayerAttributeLogRepository _playerAttrLogRepo;
        private readonly IPlayerFeatureThresholdRepository _playerFeatureThresholdRepo;
        private readonly IRoundSeatLogRepository _roundSeatLogRepo;
        private readonly IRoundDailySummaryRepository _roundDailySummaryRepo;
        private readonly IRiskEventRepository _riskEventRepo;
        private readonly IRiskEventPublisher _publisher;
        private Dictionary<string, FeatureThreshold> _thresholdsDict;

        public AllinService(
            IAccountRepository accountRepo,
            IPlayerAttributeLogRepository playerAttrLogRepo,
            IPlayerFeatureThresholdRepository playerFeatureThresholdRepo,
            IRoundSeatLogRepository roundSeatLogRepo,
            IRoundDailySummaryRepository roundDailySummaryRepo,
            IRiskEventRepository riskEventRepo,
            IRiskEventPublisher publisher)
        {
            _accountRepo = accountRepo;
            _playerAttrLogRepo = playerAttrLogRepo;
            _playerFeatureThresholdRepo = playerFeatureThresholdRepo;
            _roundSeatLogRepo = roundSeatLogRepo;
            _roundDailySummaryRepo = roundDailySummaryRepo;
            _riskEventRepo = riskEventRepo;
            _publisher = publisher;
        }

        #region 檢查玩家是否 All-in 異常
        /// <summary>
        /// 檢查玩家是否 All-in 異常
        /// 若異常，則寫入 RiskEvent 紀錄
        /// </summary>
        /// <param name="account"></param>
        /// <param name="thresholdsDict"></param>
        /// <returns></returns>
        public async Task<IEnumerable<long>> GetAllinAnomalousPlayersAsync()
        {
            _thresholdsDict = (await _playerFeatureThresholdRepo.GetAllAsync())
                .ToDictionary(
                    t => t.FeatureName,
                    t => new FeatureThreshold(t.ThresholdValue, t.Comparison)
                );

            var accounts = await _accountRepo.GetAliveAccountAsync();

            var now = DateTime.Now;
            var dateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);

            var riskEventsToInsert = new List<RiskEvent>();
            var anomalousUids = new List<long>();

            var uids = accounts.Select(x => x.Uid).ToHashSet();
            var playerAttrDict = await _playerAttrLogRepo.GetPlayerAttrDictAsync(new PlayerAttributeFilter { Uids = uids });

            foreach (var account in accounts)
            {
                var dailyFilter = new RoundDailySummaryDto.Filter
                {
                    StartTime = dateTime.AddDays(-1),
                    EndTime = dateTime.AddSeconds(-1),
                    Uid = account.Uid
                };

                var dailySummary = (await _roundDailySummaryRepo.GetByFilterAsync(dailyFilter)).FirstOrDefault();
                if (dailySummary == null)
                    continue;

                var isAllinAnomaly = CheckAllinAnomalies(dailySummary);

                if (isAllinAnomaly)
                {
                    anomalousUids.Add(account.Uid);

                    var playerAttr = playerAttrDict.GetValueOrDefault(account.Uid);
                    var riskEvent = await BuildRiskEventAsync(account.Uid, playerAttr, dailyFilter.StartTime.Value, dailyFilter.EndTime.Value);
                    riskEventsToInsert.Add(riskEvent);
                }
            }

            if (riskEventsToInsert != null || riskEventsToInsert.Any())
            {
                await _riskEventRepo.InsertAsync(riskEventsToInsert);

                await _publisher.PublishAsync();
            }                

            return anomalousUids;
        }

        /// <summary>
        /// 檢查玩家是否 All-in 異常
        /// 判斷依據：
        /// 1. All-in 機率
        /// 2. 起手牌 All-in 機率
        /// 3. 平均 All-in 思考時間
        /// 4. 弱牌 All-in 機率
        /// 若符合上述條件中有兩項 (含) 以上，則回傳 true
        /// </summary>
        /// <param name="dailySummary">玩家每日牌局統計資料</param>
        /// <param name="_thresholdsDict">各項 All-in 特徵對應的異常判斷閾值。</param>
        /// <returns>若玩家存在 All-in 異常則回傳 true，否則 false</returns>
        private bool CheckAllinAnomalies(RoundDailySummary dailySummary)
        {
            if (dailySummary == null)
                return false;

            var anomalies = new[]
            {
                CalculateAndCompare(dailySummary.TotalAllinCount, dailySummary.RoundCount, _thresholdsDict["AllinRate"]),
                CalculateAndCompare(dailySummary.PreflopAllinCount, dailySummary.TotalAllinCount, _thresholdsDict["PreflopAllinRate"]),
                CalculateAndCompare(dailySummary.TotalAllinSecs, dailySummary.TotalAllinCount, _thresholdsDict["AllinAvgSeconds"]),
                CalculateAndCompare(dailySummary.WeakHandAllinCount, dailySummary.WeakHandCount, _thresholdsDict["WeakHandAllInRate"])
            };

            return anomalies.Count(a => a) >= 2;
        }

        private bool CalculateAndCompare(double numerator, double denominator, FeatureThreshold threshold)
        {
            double actualValue = denominator > 0 ? numerator / denominator : 0;
            return RuleHelper.Compare((decimal)actualValue, threshold.Value, threshold.Comparison);
        }
        #endregion

        #region 寫入 RiskEvent 紀錄
        private async Task<RiskEvent> BuildRiskEventAsync(long playerUid, PlayerAttributeLog playerAttribute, DateTime start, DateTime end)
        {
            var detail = await GetSuspiciousAllinRoundInfosAsync(playerUid, start, end);

            return new RiskEvent
            {
                EventLv = RiskEventLv.High,
                EventType = RiskEventType.AllInAnomaly,
                EventDetail = JsonSerializer.Serialize(detail),
                RoundId = detail.RoundInfo.FirstOrDefault()?.RoundId ?? string.Empty,
                PlayerUid = playerUid,
                PlayerLv = playerAttribute.PlayerLevel,
                IsHighProfit = playerAttribute.IsHighProfit,
                IsSuspicious = true,
                IsAI = playerAttribute.IsAI,
                Handler = null,
            };
        }

        private async Task<AllInEvent> GetSuspiciousAllinRoundInfosAsync(long playerUid, DateTime startTime, DateTime endTime)
        {
            var filter = new RoundSeatLogDto.Filter
            {
                StartDateTime = startTime,
                EndDateTime = endTime,
                Uid = playerUid,
                AF = AF.Allin
            };

            var rounds = await _roundSeatLogRepo.GetByFilterAsync(filter);

            var detail = new AllInEvent
            {
                RoundInfo = rounds
                    .Where(r => r != null)
                    .Select(r => new RoundInfo
                    {
                        TableId = r.TableId,
                        RoundId = r.RoundId,
                        HandCard = r.Card
                    })
                    .ToList()
            };

            return detail;
        }
        #endregion
    }
}
