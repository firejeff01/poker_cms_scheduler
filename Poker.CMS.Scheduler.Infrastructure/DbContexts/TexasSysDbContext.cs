using Microsoft.EntityFrameworkCore;

namespace Poker.CMS.Scheduler.Infrastructure.DbContexts
{
    public class TexasSysDbContext : BaseDbContext
    {
        public TexasSysDbContext(string connectionString) : base(connectionString)
        {

        }

        // 注意，這裡的 DbSet 名稱要和資料表名稱一致
        public DbSet<Entities.TexasSys.Account> account { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entities.TexasSys.Account>()
                .HasKey(pg => new { pg.Uid });  // 定義主鍵
        }
    }
}
