using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup
{
	public class BlindLv
    {
		[JsonPropertyName("server_id")]
		public CupServerId ServerId { get; set; }

		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("lv")]
		public int Lv { get; set; }

		[JsonPropertyName("name")]
		public string Name { get; set; }

		[JsonPropertyName("ante")]
		public long Ante { get; set; }

		[JsonPropertyName("sb")]
		public long Sb { get; set; }

        [JsonPropertyName("bb")]
		public long Bb { get; set; }

		[JsonPropertyName("lv_up_sec")]
		public long LvUpSec { get; set; }

		[JsonPropertyName("time_bank_sec")]
		public long TimeBankSec { get; set; }

        [JsonPropertyName("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
