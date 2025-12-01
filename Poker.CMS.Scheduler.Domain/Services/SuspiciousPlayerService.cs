using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class SuspiciousPlayerService : ISuspiciousPlayerService
    {
        private readonly IPlayerAttributeLogRepository _playerAttrLogRepo;

        public SuspiciousPlayerService(IPlayerAttributeLogRepository playerAttrLogRepo)
        {
            _playerAttrLogRepo = playerAttrLogRepo;
        }

        public async Task UpdatePlayerFeaturesAsync(IEnumerable<long> uids)
        {
            var bulkOps = new List<WriteModel<PlayerAttributeLog>>();
            var builder = Builders<PlayerAttributeLog>.Update;

            // 1. 對 uids 裡的玩家 IsSuspicious = true
            foreach (var uid in uids)
            {
                var filter = Builders<PlayerAttributeLog>.Filter.Eq(x => x.Id, uid);
                var update = builder
                    .Set(x => x.IsSuspicious, true)
                    .Set(x => x.UpdateTime, DateTime.Now)
                    .SetOnInsert(x => x.Id, uid)
                    .SetOnInsert(x => x.PlayerLevel, (int)PlayerLevel.None)
                    .SetOnInsert(x => x.IsAI, false)
                    .SetOnInsert(x => x.IsHighProfit, false);

                bulkOps.Add(new UpdateOneModel<PlayerAttributeLog>(filter, update) { IsUpsert = true });
            }

            // 2. 對其他玩家 IsSuspicious = false
            var filterOthers = uids.Any()
                ? Builders<PlayerAttributeLog>.Filter.Nin(x => x.Id, uids)
                : Builders<PlayerAttributeLog>.Filter.Empty;

            var updateOthers = builder
                .Set(x => x.IsSuspicious, false)
                .Set(x => x.UpdateTime, DateTime.Now);

            bulkOps.Add(new UpdateManyModel<PlayerAttributeLog>(filterOthers, updateOthers));


            if (bulkOps.Any())
            {
                await _playerAttrLogRepo.BulkWriteAsync(bulkOps);
            }
        }
    }
}
