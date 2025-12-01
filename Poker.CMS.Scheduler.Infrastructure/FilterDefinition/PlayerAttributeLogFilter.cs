using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.FilterDefinition
{
    public class PlayerAttributeLogFilter : IMongoFilterDefinition<PlayerAttributeLog, Filter>
    {
        public FilterDefinition<PlayerAttributeLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<PlayerAttributeLog>.Filter;
            var filters = filterBuilder.Empty;

            if (filter.Uid.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.Id, filter.Uid);
            }

            if (filter.Uids != null && filter.Uids.Any())
            {
                filters &= filterBuilder.In(x => x.Id, filter.Uids);
            }

            return filters;
        }
    }
}
