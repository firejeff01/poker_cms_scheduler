using Microsoft.EntityFrameworkCore;

namespace Poker.CMS.Scheduler.Infrastructure.DbContexts
{
    public class GameFuntionDbContext : BaseDbContext
    {
        public GameFuntionDbContext(string connectionString) : base(connectionString)
        {

        }

        // 注意，這裡的 DbSet 名稱要和資料表名稱一致
        public DbSet<Entities.GameFunction.AgentList> _agent_list { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entities.GameFunction.AgentList>()
                .HasKey(pg => new { pg.Id, pg.AgentName });  // 定義主鍵
        }
    }
}
