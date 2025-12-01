using System.Text.Json.Serialization;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2
{
    public class RiskEventLog
    {
        [JsonPropertyName("event_id")]
        public string EventId { get; set; }

        [JsonPropertyName("remarks")]
        public string Remarks { get; set; }

        [JsonPropertyName("handler")]
        public string Handler { get; set; }

        [JsonPropertyName("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
