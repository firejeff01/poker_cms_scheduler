using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.Interface
{
    public interface IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }
    }
}
