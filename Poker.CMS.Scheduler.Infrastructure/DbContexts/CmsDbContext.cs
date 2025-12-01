using Microsoft.EntityFrameworkCore;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;

namespace Poker.CMS.Scheduler.Infrastructure.DbContexts
{
    public class CmsDbContext : BaseDbContext
    {
        public CmsDbContext(string connectionString) : base(connectionString)
        {

        }

        // 注意，這裡的 DbSet 名稱要和資料表名稱一致
        public DbSet<Entities.PokerCmsV2.ScheduledTask> scheduled_task { get; set; }
        public DbSet<Entities.PokerCmsV2.PlayerFeatureThreshold> player_feature_threshold { get; set; }
        public DbSet<Entities.PokerCmsV2.RiskEvent> risk_event { get; set; }
        public DbSet<Entities.PokerCmsV2.CupAgent> cup_agent { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RiskEvent>(b =>
            {
                b.ToTable("risk_event");
                b.Property(p => p.CreateTime)
                    .HasColumnName("create_time")
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAdd()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                b.Property(p => p.UpdateTime)
                    .HasColumnName("update_time")
                    .HasColumnType("timestamp")
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<CupAgent>(entity =>
            {
                entity.ToTable("cup_agent");
                entity.HasKey(e => new { e.CupRuleId, e.AgentId, e.CupId });
                entity.Property(e => e.CupRuleId).HasColumnName("cup_rule_id");
                entity.Property(e => e.AgentId).HasColumnName("agent_id");
                entity.Property(e => e.CupId).HasColumnName("cup_id");
            });
        }
    }
}
