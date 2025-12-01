using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSys;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSys.Interface
{
    public interface IAccountRepository
    {
        Task<List<Account>> GetAliveAccountAsync();

        Task<List<Account>> GetAccountByUidAsync(List<long> uids);
    }
}
