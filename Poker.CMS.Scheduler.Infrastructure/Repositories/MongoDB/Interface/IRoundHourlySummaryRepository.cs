using Poker.CMS.Scheduler.Infrastructure.DTO.RoundHourlySummary;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface
{
    public interface IRoundHourlySummaryRepository
    {
        Task<IEnumerable<RoundHourlySummary>> GetByFilterAsync(Filter filter);
        Task AddOrUpdateCollectionAsync(IEnumerable<RoundHourlySummary> datas);
    }
}
