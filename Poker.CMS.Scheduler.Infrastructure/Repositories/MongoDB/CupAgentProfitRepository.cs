using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB
{
    internal class CupAgentProfitRepository : ICupAgentProfitRepository
    {
        private readonly IMongoCollection<CupAgentProfit> _collection;

        public CupAgentProfitRepository(IMongoDbRepository mongoDb)
        {
            _collection = mongoDb.GetCollection<CupAgentProfit>();
        }

        public async Task BulkWriteAsync(IEnumerable<WriteModel<CupAgentProfit>> bulkOps)
        {
            if (bulkOps == null || !bulkOps.Any())
                return;

            await _collection.BulkWriteAsync(
                bulkOps,
                new BulkWriteOptions { IsOrdered = false }
            );
        }

        public async Task InsertManyAsync(IEnumerable<CupAgentProfit> entities)
        {
            if (entities == null || !entities.Any())
                return;

            await _collection.InsertManyAsync(entities);
        }

        public async Task<IEnumerable<CupAgentProfit>> GetByCupRuleIdAsync(int cupRuleId)
        {
            var filter = Builders<CupAgentProfit>.Filter.Eq(x => x.CupRuleId, cupRuleId);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<IEnumerable<CupAgentProfit>> GetByAgentIdAsync(int agentId)
        {
            var filter = Builders<CupAgentProfit>.Filter.Eq(x => x.AgentId, agentId);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<IEnumerable<CupAgentProfit>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Builders<CupAgentProfit>.Filter.And(
                Builders<CupAgentProfit>.Filter.Gte(x => x.StartTime, startDate),
                Builders<CupAgentProfit>.Filter.Lte(x => x.EndTime, endDate)
            );
            return await _collection.Find(filter).ToListAsync();
        }
    }
}
