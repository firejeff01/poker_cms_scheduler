using Poker.CMS.Common.Enums;
using System.Text.Json.Serialization;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.GameFunction
{
	public class AgentList
    {
        public int Id { get; set; }
        public string? AgentName { get; set; }
        public int GaId { get; set; }
        public string? CompanyName { get; set; }
        public string? SecretKey { get; set; }
        public long Rake { get; set; }
        public long GoldSplit { get; set; }
        public long ShopSplit { get; set; }
        public long EvSplit { get; set; }
        public long SafeSplit { get; set; }
        public long MasterSplit { get; set; }
        public int DelFl { get; set; }
        public int FreezeFl { get; set; }
        public int JoinSeaFl { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? LastUpdateTime { get; set; }
    }
}
