using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.RoundDailySummary;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB
{
    public class RoundDailySummaryRepository : IRoundDailySummaryRepository
    {
        private readonly IMongoCollection<RoundDailySummary> _collection;
        private readonly IMongoFilterDefinition<RoundDailySummary, Filter> _filter;

        public RoundDailySummaryRepository(
            IMongoDbRepository mongoDb,
            IMongoFilterDefinition<RoundDailySummary, Filter> filter)
        {
            _collection = mongoDb.GetCollection<RoundDailySummary>();
            _filter = filter;
        }

        public async Task<IEnumerable<RoundDailySummary>> GetByFilterAsync(Filter filter)
        {
            var filterDefinition = _filter.GetFilterDefinition(filter);

            return await _collection.Find(filterDefinition).ToListAsync();
        }

        public async Task AddOrUpdateCollectionAsync(IEnumerable<RoundDailySummary> datas)
        {
            foreach (var data in datas)
            {
                await _collection.ReplaceOneAsync(
                    x => x.Id == data.Id,
                    data,
                    new ReplaceOptions { IsUpsert = true }
                );
            }
        }
    }
}
