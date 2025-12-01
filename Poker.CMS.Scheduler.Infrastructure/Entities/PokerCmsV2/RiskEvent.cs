using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2
{
    public class RiskEvent
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("event_lv")]
        public RiskEventLv EventLv { get; set; }

        [JsonPropertyName("event_type")]
        public RiskEventType EventType { get; set; }

        [JsonPropertyName("event_detail")]
        public string EventDetail { get; set; }

        [JsonPropertyName("round_id")]
        public string? RoundId { get; set; }

        [JsonPropertyName("player_uid")]
        public long PlayerUid { get; set; }

        [JsonPropertyName("player_lv")]
        public int PlayerLv { get; set; }

        [JsonPropertyName("is_high_profit")]
        public bool IsHighProfit { get; set; }

        [JsonPropertyName("is_suspicious")]
        public bool IsSuspicious { get; set; }

        [JsonPropertyName("is_ai")]
        public bool IsAI { get; set; }

        [JsonPropertyName("processing_status")]
        public ProcessingStatus ProcessingStatus { get; set; } = ProcessingStatus.Pending;

        [JsonPropertyName("handler")]
        public string? Handler { get; set; }

        [JsonPropertyName("create_time")]
        public DateTime? CreateTime { get; set; }

        [JsonPropertyName("update_time")]
        public DateTime? UpdateTime { get; set; }
    }
}
