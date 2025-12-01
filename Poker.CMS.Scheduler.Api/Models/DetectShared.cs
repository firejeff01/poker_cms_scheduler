using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Api.Models
{
    public class DetectShared
    {
        public SharedAccountType Reason { get; set; }

        public List<DetectSharedRecord>? Recoeds { get; set; }
    }

    public class DetectSharedRecord
    {
        public string MachineCode { get; set; } = string.Empty;
        public string LoginTime { get; set; } = string.Empty;

    }
}
