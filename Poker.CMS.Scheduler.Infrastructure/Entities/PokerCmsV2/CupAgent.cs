using System.Text.Json.Serialization;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2
{
	public class CupAgent
    {
		[JsonPropertyName("cup_rule_id")]
		public int CupRuleId { get; set; }

		[JsonPropertyName("agent_id")]
		public int AgentId { get; set; }

		[JsonPropertyName("cup_id")]
		public int CupId { get; set; }

		[JsonPropertyName("ga_gold_split")]
		public long GaGoldSplit { get; set; }

		[JsonPropertyName("agent_gold_split")]
		public long AgentGoldSplit { get; set; }

		[JsonPropertyName("game_gold_split")]
		public long GameGoldSplit { get; set; }
    }
}
