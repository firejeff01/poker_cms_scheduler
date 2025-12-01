using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.FilterDefinition
{
    public class RoundSeatLogFilter : IMongoFilterDefinition<RoundSeatLog, Filter>
    {
        public FilterDefinition<RoundSeatLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<RoundSeatLog>.Filter;

            var filters = filterBuilder.Gte(x => x.RoundEndTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.RoundEndTime, filter.EndDateTime);

            if (filter.Uid.HasValue)
                filters &= filterBuilder.Eq(x => x.Uid, filter.Uid);

            if (filter.AF.HasValue)
                filters &= filterBuilder.Eq(x => x.AF, (int)filter.AF);

            return filters;
        }
    }
}
