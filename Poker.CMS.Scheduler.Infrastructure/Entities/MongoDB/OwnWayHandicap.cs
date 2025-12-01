using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Scheduler.Infrastructure.Entities.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("own_way_handicap")]
    public sealed class OwnWayHandicap : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("master_player")]
        public string MasterPlayer { get; set; } = "";

        [BsonElement("tablemates")]
        public string Tablemates { get; set; }

        [BsonElement("round_id_list")]
        public string RoundIdList { get; set; } = "";

        [BsonElement("own_way_score")]
        public int OwnWayScore { get; set; }

        [BsonElement("start_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime StartTime { get; set; }

        [BsonElement("end_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime EndTime { get; set; }
    }
}
