using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.RoundDailySummary;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.FilterDefinition
{
    public class RoundDailySummaryFilter : IMongoFilterDefinition<RoundDailySummary, Filter>
    {
        public FilterDefinition<RoundDailySummary> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<RoundDailySummary>.Filter; 
            var filters = filterBuilder.Empty;

            if (filter.StartTime.HasValue && filter.EndTime.HasValue)
            {
                filters &= filterBuilder.Gte(x => x.StartTime, filter.StartTime) &
                          filterBuilder.Lte(x => x.EndTime, filter.EndTime);
            }

            if (filter.Uid.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.Uid, filter.Uid);
            }

            return filters;
        }
    }
}
