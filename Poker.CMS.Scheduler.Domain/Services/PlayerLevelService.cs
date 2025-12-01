using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.DTO;
using Poker.CMS.Scheduler.Domain.Helper;
using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSys;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSys.Interface;
using RoundDailySummaryDto = Poker.CMS.Scheduler.Infrastructure.DTO.RoundDailySummary;
using RoundHourlySummaryDto = Poker.CMS.Scheduler.Infrastructure.DTO.RoundHourlySummary;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class PlayerLevelService : IPlayerLevelService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IRoundHourlySummaryRepository _roundHourlySummaryRepo;
        private readonly IRoundDailySummaryRepository _roundDailySummaryRepo;
        private readonly IPlayerAttributeLogRepository _playerAttrLogRepo;
        private readonly IPlayerFeatureThresholdRepository _playerFeatureThresholdRepo;
        private readonly double _hoursPerDay;
        private Dictionary<string, FeatureThreshold> _thresholdsDict;

        public PlayerLevelService(
            IConfiguration config,
            IAccountRepository accountRepo,
            IRoundHourlySummaryRepository roundHourlySummaryRepo,
            IRoundDailySummaryRepository roundDailySummaryRepo,
            IPlayerAttributeLogRepository playerAttrLogRepo,
            IPlayerFeatureThresholdRepository playerFeatureThresholdRepo)
        {
            _accountRepo = accountRepo;
            _roundHourlySummaryRepo = roundHourlySummaryRepo;
            _roundDailySummaryRepo = roundDailySummaryRepo;
            _playerAttrLogRepo = playerAttrLogRepo;
            _playerFeatureThresholdRepo = playerFeatureThresholdRepo;
            _hoursPerDay = config.GetValue<double>("RiskConfig:ShortTermHours");
        }
        
        public async Task UpdatePlayerLevelLogAsync()
        {
            _thresholdsDict = (await _playerFeatureThresholdRepo.GetAllAsync())
                .ToDictionary(
                    t => t.FeatureName,
                    t => new FeatureThreshold(t.ThresholdValue, t.Comparison)
                );

            var accounts = await _accountRepo.GetAliveAccountAsync();

            var logDict = (await _playerAttrLogRepo.GetByFilterAsync(new Filter()))
                .ToDictionary(x => x.Id, x => x);

            var bulkOps = accounts
                .Select(async account =>
                {
                    var newLevel = await GetPlayerLevel(account);
                    logDict.TryGetValue(account.Uid, out var existingLog);
                    var currentLevel = existingLog != null ? (PlayerLevel)existingLog.PlayerLevel : PlayerLevel.None;

                    return newLevel > currentLevel
                        ? new UpdateOneModel<PlayerAttributeLog>(
                            Builders<PlayerAttributeLog>.Filter.Eq(x => x.Id, account.Uid),
                            BuildUpdateDefinition(newLevel, account.Uid)
                          )
                        { IsUpsert = true }
                        : null;
                })
                .Select(t => t.Result)
                .Where(op => op != null)
                .ToList();


            if (bulkOps.Any())
            {
                await _playerAttrLogRepo.BulkWriteAsync(bulkOps);
            }
        }

        private UpdateDefinition<PlayerAttributeLog> BuildUpdateDefinition(PlayerLevel newLevel, long uid)
        {
            var builder = Builders<PlayerAttributeLog>.Update;
            return builder
                .Set(x => x.PlayerLevel, (int)newLevel)
                .Set(x => x.UpdateTime, DateTime.UtcNow)
                .SetOnInsert(x => x.Id, uid)
                .SetOnInsert(x => x.IsHighProfit, false)
                .SetOnInsert(x => x.IsSuspicious, false)
                .SetOnInsert(x => x.IsAI, false);
        }

        private async Task<PlayerLevel> GetPlayerLevel(Account account)
        {
            if (await CheckNewRegisteredAsync(account))
            {
                return PlayerLevel.NewRegistered;
            }

            return await CheckOtherLevelsAsync(account);
        }

        private async Task<bool> CheckNewRegisteredAsync(Account account)
        {
            var registeredDays = (decimal)(DateTime.UtcNow - account.CreateTime).TotalDays;
            var daysThreshold = _thresholdsDict["NewRegisteredDays"];
            var roundsThreshold = _thresholdsDict["NewRegisteredRounds"];

            // 先判斷註冊天數規則
            if (!RuleHelper.Compare(registeredDays, daysThreshold.Value, daysThreshold.Comparison))
                return false;

            // 取得玩家總局數
            var totalRounds = (decimal)(await _roundHourlySummaryRepo
                .GetByFilterAsync(new RoundHourlySummaryDto.Filter { Uid = account.Uid }))
                .Sum(x => x.RoundCount);

            // 判斷總局數規則
            return RuleHelper.Compare(totalRounds, roundsThreshold.Value, roundsThreshold.Comparison);
        }

        private async Task<PlayerLevel> CheckOtherLevelsAsync(Account account)
        {
            var dailySummary = (await _roundDailySummaryRepo.GetByFilterAsync(
                new RoundDailySummaryDto.Filter { Uid = account.Uid }
            )).FirstOrDefault();

            var avgRoundsPerHour = (dailySummary?.RoundCount ?? 0) / _hoursPerDay;

            var levelOrder = new[]
            {
                PlayerLevel.Top,
                PlayerLevel.Expert,
                PlayerLevel.Professional,
                PlayerLevel.Senior,
                PlayerLevel.Intermediate,
                PlayerLevel.Junior,
                PlayerLevel.Beginner
            };

            foreach (var level in levelOrder)
            {
                var feature = $"{level}AvgRounds";
                var threshold = _thresholdsDict[feature];
                if (RuleHelper.Compare((decimal)avgRoundsPerHour, threshold.Value, threshold.Comparison))
                    return level;
            }

            // 預設為 Beginner
            return PlayerLevel.Beginner;
        }
    }
}
