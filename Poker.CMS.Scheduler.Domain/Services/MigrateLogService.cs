using MongoDB.Driver;
using Poker.CMS.Common.Helpers.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class MigrateLogService : IMigrateLogService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly ICacheHelper _cacheHelper;

        public MigrateLogService(
            IMongoDbRepository mongoDb,
            ICacheHelper cacheHelper)
        {
            _mongoDb = mongoDb;
            _cacheHelper = cacheHelper;
        }

        public async Task WriteAsync(DateTime start, DateTime end)
        {
            var collection = _mongoDb.GetCollection<MigrateLog>();

            var data = new MigrateLog
            {
                StartTime = start,
                EndTime = end,
            };

            var filter = Builders<MigrateLog>.Filter.Empty;
            await collection.DeleteManyAsync(filter);
            await collection.InsertOneAsync(data);

            _cacheHelper.Set("GetLastMigrateCompleteTime", () => end, TimeSpan.FromMinutes(30));
        }

        public async Task<DateTime> GetLastMigrateCompleteTime()
        {
            var collection = _mongoDb.GetCollection<MigrateLog>();
            var filter = Builders<MigrateLog>.Filter.Empty;

            var find = await collection.FindAsync<MigrateLog>(filter);
            var migrateLog = await find.SingleOrDefaultAsync();

            if (migrateLog == null)
            {
                return DateTime.Now;
            }

            return migrateLog.EndTime.ToLocalTime();
        }
    }
}
