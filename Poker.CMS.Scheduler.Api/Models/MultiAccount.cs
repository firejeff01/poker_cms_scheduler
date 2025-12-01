namespace Poker.CMS.Scheduler.Api.Models
{
    public class MultiAccount
    {
        public long MainUid { get; set; }
        public List<long>? SubUid { get; set; }
        public string Ip { get; set; } = string.Empty;
        public string MachineCode { get; set; } = string.Empty;
        public string LoginTime { get; set; } = string.Empty;
    }
}
