using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Scheduler.Infrastructure.Entities.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("player_high_profit")]
    public class PlayerHighProfit : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("account")]
        public string Account { get; set; } = "";

        [BsonElement("nickname")]
        public string Nickname { get; set; } = "";

        [BsonElement("profit")]
        public long Profit { get; set; }

        [BsonElement("start_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime StartTime { get; set; }

        [BsonElement("end_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime EndTime { get; set; }
    }
}

        

