using Microsoft.EntityFrameworkCore;

namespace Poker.CMS.Scheduler.Infrastructure.DbContexts
{
    public class TexasCupDbContext : BaseDbContext
    {
        public TexasCupDbContext(string connectionString) : base(connectionString)
        {

        }

        // 注意，這裡的 DbSet 名稱要和資料表名稱一致
        public DbSet<Entities.TexasCup.BlindLv> _blind_lv { get; set; }
        public DbSet<Entities.TexasCup.CupRule> _cup_rule { get; set; }
        public DbSet<Entities.TexasCup.CupStatus> _cup_status { get; set; }
        public DbSet<Entities.TexasCup.PlayerData> _player_data { get; set; }
        public DbSet<Entities.TexasCup.RoundSeatLog> round_seat_log { get; set; }
        public DbSet<Entities.TexasCup.CupAgentLog> _cup_agent_log { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entities.TexasCup.CupRule>()
                .HasKey(pg => new { pg.Id });  // 定義主鍵

            modelBuilder.Entity<Entities.TexasCup.CupStatus>()
                .HasKey(pg => new { pg.Id });  // 定義主鍵

            modelBuilder.Entity<Entities.TexasCup.PlayerData>()
                .HasKey(pg => new { pg.ServerId, pg.CupRuleId, pg.CupEdition, pg.Uid });  // 定義主鍵

            modelBuilder.Entity<Entities.TexasCup.RoundSeatLog>()
                .HasKey(pg => new { pg.Id });

            modelBuilder.Entity<Entities.TexasCup.CupAgentLog>()
                .HasKey(pg => new { pg.CupId, pg.AgentId });
        }
    }
}
