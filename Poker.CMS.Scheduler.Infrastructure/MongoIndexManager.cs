using Poker.CMS.Common.Interface;
using Poker.CMS.Scheduler.Infrastructure.IndexDefinitions.Interface;

namespace Poker.CMS.Scheduler.Infrastructure
{
    public class MongoIndexManager
    {
        private readonly IEnumerable<IMongoIndexDefinition> _indexDefinitions;
        private readonly INotifier _notifier;

        public MongoIndexManager(IEnumerable<IMongoIndexDefinition> indexDefinitions, INotifier notifier)
        {
            _indexDefinitions = indexDefinitions;
            _notifier = notifier;
        }

        public async Task EnsureAllIndexesAsync()
        {
            // 加 index 失敗的話不能影響服務啟動, 須發告警訊息
            try
            {
                foreach (var def in _indexDefinitions)
                {
                    await def.EnsureIndexesAsync();
                }
            }
            catch (Exception ex)
            {
                await _notifier.SendAsync("MongoDB Index Creation Failed: " + ex.Message);
            }
        }

    }
}
