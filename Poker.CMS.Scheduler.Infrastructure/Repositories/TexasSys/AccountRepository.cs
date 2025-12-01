using Microsoft.EntityFrameworkCore;
using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSys;
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSys.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSys
{
    public class AccountRepository : IAccountRepository
    {
        private readonly TexasSysDbContext _dbContext;

        public AccountRepository(TexasSysDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Account>> GetAliveAccountAsync()
        {
            return await _dbContext.account.AsNoTracking()
                            .Where(x => !x.DelFl)
                            .ToListAsync();
        }

        public async Task<List<Account>> GetAccountByUidAsync(List<long> uids)
        {
           return await _dbContext.account.AsNoTracking()
                            .Where(e => uids.Contains(e.Uid))
                            .ToListAsync();
        }
    }
}
