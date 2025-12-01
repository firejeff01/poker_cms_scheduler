using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.RoundHourlySummary;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB
{
    public class RoundHourlySummaryRepository : IRoundHourlySummaryRepository
    {
        private readonly IMongoCollection<RoundHourlySummary> _collection;
        private readonly IMongoFilterDefinition<RoundHourlySummary, Filter> _filter;

        public RoundHourlySummaryRepository(
            IMongoDbRepository mongoDb,
            IMongoFilterDefinition<RoundHourlySummary, Filter> filter)
        {
            _collection = mongoDb.GetCollection<RoundHourlySummary>();
            _filter = filter;
        }

        public async Task<IEnumerable<RoundHourlySummary>> GetByFilterAsync(Filter filter)
        {
            var filterDefinition = _filter.GetFilterDefinition(filter);

            return await _collection.Find(filterDefinition).ToListAsync();
        }

        public async Task AddOrUpdateCollectionAsync(IEnumerable<RoundHourlySummary> datas)
        {
            await _collection.InsertManyAsync(datas);
        }
    }
}
