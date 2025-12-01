using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup
{
	public class CupAgentLog
    {
		[JsonPropertyName("cup_id")]
		public int CupId { get; set; }
		[JsonPropertyName("AgentId")]
		public int AgentId { get; set; }
		[JsonPropertyName("contribution_ratio")]
		public int ContributionRatio { get; set; }
		[JsonPropertyName("register_ppl")]
		public int RegisterPpl { get; set; }
		[JsonPropertyName("total_buy_time")]
		public int TotalBuyTime { get; set; }
		[JsonPropertyName("total_rebuy_time")]
		public int TotalRebuyTime { get; set; }
        [JsonPropertyName("total_gold")]
		public long TotalGold { get; set; }
		[JsonPropertyName("total_ticket")]
		public int TotalTicket { get; set; }
    }
}
