using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface
{
	public interface ICupPlayerProfitRepository
	{
		Task InsertManyAsync(IEnumerable<CupPlayerProfit> entities);
		Task<IEnumerable<CupPlayerProfit>> GetByCupRuleIdAsync(int cupRuleId);
		Task<IEnumerable<CupPlayerProfit>> GetByAgentIdAsync(int agentId);
		Task<IEnumerable<CupPlayerProfit>> GetByUidAsync(long uid);
	}
}


