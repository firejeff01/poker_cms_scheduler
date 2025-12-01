using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.RoundHourlySummary;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.FilterDefinition
{
    public class RoundHourlySummaryFilter : IMongoFilterDefinition<RoundHourlySummary, Filter>
    {
        public FilterDefinition<RoundHourlySummary> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<RoundHourlySummary>.Filter;
            var filters = filterBuilder.Empty;

            if (filter.StartDateTime.HasValue)
            {
                filters &= filterBuilder.Gte(x => x.StartTime, filter.StartDateTime);
            }

            if (filter.EndDateTime.HasValue)
            {
                filters &= filterBuilder.Lte(x => x.EndTime, filter.EndDateTime);
            }

            if (filter.Uid.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.Uid, filter.Uid);
            }

            return filters;
        }
    }
}
