using Poker.CMS.Scheduler.Infrastructure.DTO.RoundDailySummary;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface
{
    public interface IRoundDailySummaryRepository
    {
        Task<IEnumerable<RoundDailySummary>> GetByFilterAsync(Filter filter);
        Task AddOrUpdateCollectionAsync(IEnumerable<RoundDailySummary> datas);
    }
}
