using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB
{
    internal class PlayerAttributeLogRepository : IPlayerAttributeLogRepository
    {
        private readonly IMongoCollection<PlayerAttributeLog> _collection;
        private readonly IMongoFilterDefinition<PlayerAttributeLog, Filter> _filter;

        public PlayerAttributeLogRepository(
            IMongoDbRepository mongoDb,
            IMongoFilterDefinition<PlayerAttributeLog, Filter> filter)
        {
            _collection = mongoDb.GetCollection<PlayerAttributeLog>();
            _filter = filter;
        }

        public async Task<IEnumerable<PlayerAttributeLog>> GetByFilterAsync(Filter filter)
        {
            var filterDefinition = _filter.GetFilterDefinition(filter);

            return await _collection.Find(filterDefinition).ToListAsync();
        }

        public async Task BulkWriteAsync(IEnumerable<WriteModel<PlayerAttributeLog>> bulkOps)
        {
            if (bulkOps == null || !bulkOps.Any())
                return;

            await _collection.BulkWriteAsync(
                bulkOps,
                new BulkWriteOptions { IsOrdered = false }
            );
        }

        public async Task<Dictionary<long, PlayerAttributeLog>> GetPlayerAttrDictAsync(Filter filter)
        {
            var playerAttributes = await GetByFilterAsync(filter);

            return playerAttributes.ToDictionary(a => a.Id);
        }
    }
}
