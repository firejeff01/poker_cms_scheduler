using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSys;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;
using PlayerHighProfitDto = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerHighProfit.PlayerHighProfit;
using PlayerHighProfitEntity = Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB.PlayerHighProfit;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class PlayerHighProfitService : IPlayerHighProfitService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IRoundSeatLogRepository _roundSeatLogRepo;
        private readonly IPlayerAttributeLogRepository _playerAttrLogRepo;

        public PlayerHighProfitService(
            IMongoDbRepository mongoDb,
            IRoundSeatLogRepository roundSeatLogRepo,
            IPlayerAttributeLogRepository playerAttrLogRepo)
        {
            _mongoDb = mongoDb;
            _roundSeatLogRepo = roundSeatLogRepo;
            _playerAttrLogRepo = playerAttrLogRepo;
        }

        #region 彙總每個小時的高營利玩家資料
        public async Task UpdatePlayerHighProfitAsync(DateTime startDateTime, DateTime endDateTime)
        {
            var collection = _mongoDb.GetCollection<PlayerHighProfitEntity>();

            //await collection.DeleteManyAsync(FilterDefinition<PlayerHighProfitEntity>.Empty);

            var dtos = await GetPlayerHighProfitAsync(startDateTime, endDateTime) ?? new List<PlayerHighProfitDto>();

            var entities = dtos.Select(d => new PlayerHighProfitEntity
            {
                Uid = d.Uid,
                Account = d.Account,
                Nickname = d.Nickname,
                Profit = d.Profit,
                StartTime = d.StartTime,
                EndTime = d.EndTime
            })
            .Where(d => d.Profit > 0)
            .ToList();

            await UpdatePlayerFeaturesAsync(entities);

            if (entities.Count == 0) 
                return;

            await collection.InsertManyAsync(entities, new InsertManyOptions { IsOrdered = false });
        }
        #endregion

        /// <summary>
        /// 取得指定時間區間的 PlayerHighProfit 資料
        /// </summary>
        private async Task<List<PlayerHighProfitDto>> GetPlayerHighProfitAsync(DateTime startUtc, DateTime endUtc)
        {
            // 你自己的 RoundSeatLog.Filter Dto，欄位名稱請依實際型別調整
            var filter = new Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog.Filter
            {
                StartDateTime = startUtc,
                EndDateTime = endUtc,
                // 如有 TableId / AgentId 等條件可一併塞進來
            };

            // 只要從 Mongo 撈資料回來，後面都在記憶體計算
            var logs = await _roundSeatLogRepo.GetByFilterAsync(filter);

            // 取前 10%（或用你傳進來的參數）
            const decimal topFraction = 0.10m;

            // GroupBy Uid（同時保留 Account/Nickname）
            var grouped = logs
                .GroupBy(l => new { l.Uid, l.Account, l.Nickname })
                .Select(g => new PlayerHighProfitDto
                {
                    Uid = g.Key.Uid,
                    Account = g.Key.Account ?? string.Empty,
                    Nickname = g.Key.Nickname ?? string.Empty,
                    Profit = g.Sum(x => x.GoldAdd), // 注意 long Sum
                    StartTime = startUtc,
                    EndTime = endUtc
                })
                .Where(x => x.Profit > 0)
                .OrderByDescending(x => x.Profit)
                .ThenBy(x => x.Uid)
                .ToList();

            // 依總數計算「前幾％」
            var cutoff = (int)Math.Ceiling(grouped.Count * (double)topFraction);
            if (cutoff < grouped.Count)
                grouped = grouped.Take(cutoff).ToList();

            return grouped;
        }

        private async Task UpdatePlayerFeaturesAsync(List<PlayerHighProfitEntity> entities)
        {
            var highProfitUids = entities.Select(e => e.Uid).ToHashSet();
            var bulkOps = new List<WriteModel<PlayerAttributeLog>>();
            var builder = Builders<PlayerAttributeLog>.Update;

            // 1. 對 entities 裡的玩家 IsHighProfit = true
            foreach (var entity in entities)
            {
                var filter = Builders<PlayerAttributeLog>.Filter.Eq(x => x.Id, entity.Uid);
                var update = builder
                    .Set(x => x.IsHighProfit, true)
                    .Set(x => x.UpdateTime, DateTime.Now)
                    .SetOnInsert(x => x.Id, entity.Uid)
                    .SetOnInsert(x => x.PlayerLevel, (int)PlayerLevel.None)
                    .SetOnInsert(x => x.IsSuspicious, false)
                    .SetOnInsert(x => x.IsAI, false);

                bulkOps.Add(new UpdateOneModel<PlayerAttributeLog>(filter, update) { IsUpsert = true });
            }

            // 2. 對其他玩家 IsHighProfit = false
            var filterOthers = highProfitUids.Any()
                ? Builders<PlayerAttributeLog>.Filter.Nin(x => x.Id, highProfitUids)
                : Builders<PlayerAttributeLog>.Filter.Empty;

            var updateOthers = builder
                .Set(x => x.IsHighProfit, false)
                .Set(x => x.UpdateTime, DateTime.Now);

            bulkOps.Add(new UpdateManyModel<PlayerAttributeLog>(filterOthers, updateOthers));

            if (bulkOps.Any())
            {
                await _playerAttrLogRepo.BulkWriteAsync(bulkOps);
            }
        }
    }
}
