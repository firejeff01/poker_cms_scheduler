using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace Poker.CMS.Scheduler.Infrastructure.DbContexts
{
    public class BaseDbContext : DbContext
    {
        private string _connectString;

        public BulkConfig BulkOptions { get; } = new BulkConfig
        {
            BulkCopyTimeout = 60,      // 秒
            BatchSize = 1_000
        };

        public BaseDbContext(string connectionString)
        {
            _connectString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options
                .UseMySql(
                    _connectString,
                    ServerVersion.AutoDetect(_connectString)
                )
                .UseSnakeCaseNamingConvention();   // ← 全局啟用 snake_case

        public Task BulkInsertWithDefaultsAsync<T>(IList<T> list) where T : class
        {
            return this.BulkInsertAsync(list, BulkOptions);
        }

    }
}
