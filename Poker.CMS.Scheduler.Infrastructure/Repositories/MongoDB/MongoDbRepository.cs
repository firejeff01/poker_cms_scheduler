using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;
using Poker.CMS.Scheduler.Shared.Settings;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB
{
    public class MongoDbRepository : IMongoDbRepository
    {
        private readonly IMongoDatabase _database;

        public MongoDbRepository(IOptions<ConnectionStrings> config)
        {
            var client = new MongoClient(config.Value.MongoDB.PokerCMS);
            _database = client.GetDatabase("poker_cms");
        }

        public IMongoCollection<T> GetCollection<T>()
        {
            var collectionName = MongoCollectionExtensions.GetCollectionName<T>();
            return _database.GetCollection<T>(collectionName).WithWriteConcern(WriteConcern.WMajority);
        }

    }
}
