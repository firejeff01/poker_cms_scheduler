using Microsoft.EntityFrameworkCore;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSysLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker.CMS.Scheduler.Infrastructure.DbContexts
{
    public class TexasSysLogDbContext : BaseDbContext
    {
        public TexasSysLogDbContext(string connectionString) : base(connectionString)
        {

        }

        // 注意，這裡的 DbSet 名稱要和資料表名稱一致
        public DbSet<Entities.TexasSysLog.LoginLog> login_log { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LoginLog>().HasNoKey();
        }
    }
}
