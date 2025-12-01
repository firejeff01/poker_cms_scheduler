using System.Text.Json.Serialization;

namespace Poker.CMS.Scheduler.Domain.DTO
{
    public class AllInEvent
    {
        [JsonPropertyName("round_ids")]
        public List<RoundInfo> RoundInfo { get; set; } = new();
    }

    public class RoundInfo
    {
        [JsonPropertyName("table_id")]
        public int TableId { get; set; }

        [JsonPropertyName("round_id")]
        public string RoundId { get; set; }

        [JsonPropertyName("hand_card")]
        public string HandCard { get; set; }
    }
}
