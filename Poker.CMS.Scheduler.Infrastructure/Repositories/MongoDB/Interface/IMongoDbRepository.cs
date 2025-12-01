using MongoDB.Driver;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface
{
    public interface IMongoDbRepository
    {
        IMongoCollection<T> GetCollection<T>();
    }
}
