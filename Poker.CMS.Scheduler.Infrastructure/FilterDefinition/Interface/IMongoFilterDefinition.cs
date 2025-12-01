using MongoDB.Driver;

namespace Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface
{
    public interface IMongoFilterDefinition<TDbModel, TFilter>
        where TDbModel : class
        where TFilter : class
    {
        FilterDefinition<TDbModel> GetFilterDefinition(TFilter filter);
    }
}
