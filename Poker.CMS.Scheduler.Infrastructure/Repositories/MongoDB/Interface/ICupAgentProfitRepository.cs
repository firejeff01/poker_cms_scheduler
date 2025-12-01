using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface
{
    public interface ICupAgentProfitRepository
    {
        Task BulkWriteAsync(IEnumerable<WriteModel<CupAgentProfit>> bulkOps);
        Task InsertManyAsync(IEnumerable<CupAgentProfit> entities);
        Task<IEnumerable<CupAgentProfit>> GetByCupRuleIdAsync(int cupRuleId);
        Task<IEnumerable<CupAgentProfit>> GetByAgentIdAsync(int agentId);
        Task<IEnumerable<CupAgentProfit>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
