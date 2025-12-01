using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("player_attribute_log")]
    public class PlayerAttributeLog
    {
        /// <summary>
        /// Id：玩家Uid
        /// </summary>
        [BsonElement("_id")]
        public long Id { get; set; }

        /// <summary>
        /// 玩家等級
        /// </summary>
        [BsonElement("player_level")]
        public int PlayerLevel { get; set; }

        /// <summary>
        /// 是否高盈利玩家
        /// </summary>
        [BsonElement("is_high_profit")]
        public bool IsHighProfit { get; set; }

        /// <summary>
        /// 是否可疑玩家
        /// </summary>
        [BsonElement("is_suspicious")]
        public bool IsSuspicious { get; set; }

        /// <summary>
        /// 是否 AI 玩家
        /// </summary>
        [BsonElement("is_ai")]
        public bool IsAI { get; set; }

        [BsonElement("update_time")]
        public DateTime UpdateTime { get; set; }
    }
}
