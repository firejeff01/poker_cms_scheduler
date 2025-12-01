using System.Text.Json.Serialization;
namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasSysLog
{
    public class LoginLog
    {
        [JsonPropertyName("game_id")]
        public int GameId { get; set; }

        [JsonPropertyName("server_id")]
        public int ServerId { get; set; }

        [JsonPropertyName("uid")]
        public long Uid { get; set; }

        [JsonPropertyName("ga_id")]
        public int GaId { get; set; }

        [JsonPropertyName("agent_id")]
        public int AgentId { get; set; }

        [JsonPropertyName("uid3")]
        public string Uid3 { get; set; } = string.Empty;

        [JsonPropertyName("login_type")]
        public int LoginType { get; set; }

        [JsonPropertyName("cmd1")]
        public int Cmd1 { get; set; }

        [JsonPropertyName("error_code")]
        public int ErrorCode { get; set; }

        [JsonPropertyName("machine_code")]
        public string MachineCode { get; set; } = string.Empty;

        [JsonPropertyName("ip")]
        public string Ip { get; set; } = string.Empty;

        [JsonPropertyName("create_time")]
        public DateTime CreateTime { get; set; }
    }
}
