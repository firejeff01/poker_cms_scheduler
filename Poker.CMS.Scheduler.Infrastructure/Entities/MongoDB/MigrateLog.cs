using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("migrate_log")]
    public class MigrateLog
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("start_time")]
        public DateTime StartTime { get; set; }

        [BsonElement("end_time")]
        public DateTime EndTime { get; set; }
    }

}
