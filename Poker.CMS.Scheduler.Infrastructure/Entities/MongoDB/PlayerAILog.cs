using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Scheduler.Infrastructure.Entities.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("player_ai_log")]
    public sealed class PlayerAiLog : IDbModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("master_player")]
        public string MasterPlayer { get; set; } = "";

        [BsonElement("total_rounds")]
        public int TotalRounds { get; set; }

        [BsonElement("average_bet_seconds")]
        public decimal AverageBetSeconds { get; set; }

        [BsonElement("average_bet_deviation_seconds")]
        public decimal AverageBetDeviationSeconds { get; set; }

        [BsonElement("start_time")]
        public DateTime StartTime { get; set; }

        [BsonElement("end_time")]
        public DateTime EndTime { get; set; }
    }
}

