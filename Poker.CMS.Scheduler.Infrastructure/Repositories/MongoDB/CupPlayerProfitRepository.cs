using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB
{
	internal class CupPlayerProfitRepository : ICupPlayerProfitRepository
	{
		private readonly IMongoCollection<CupPlayerProfit> _collection;

		public CupPlayerProfitRepository(IMongoDbRepository mongoDb)
		{
			_collection = mongoDb.GetCollection<CupPlayerProfit>();
		}

		public async Task InsertManyAsync(IEnumerable<CupPlayerProfit> entities)
		{
			if (entities == null || !entities.Any())
				return;

			await _collection.InsertManyAsync(entities);
		}

		public async Task<IEnumerable<CupPlayerProfit>> GetByCupRuleIdAsync(int cupRuleId)
		{
			var filter = Builders<CupPlayerProfit>.Filter.Eq(x => x.CupRuleId, cupRuleId);
			return await _collection.Find(filter).ToListAsync();
		}

		public async Task<IEnumerable<CupPlayerProfit>> GetByAgentIdAsync(int agentId)
		{
			var filter = Builders<CupPlayerProfit>.Filter.Eq(x => x.AgentId, agentId);
			return await _collection.Find(filter).ToListAsync();
		}

		public async Task<IEnumerable<CupPlayerProfit>> GetByUidAsync(long uid)
		{
			var filter = Builders<CupPlayerProfit>.Filter.Eq(x => x.Uid, uid);
			return await _collection.Find(filter).ToListAsync();
		}
	}
}


