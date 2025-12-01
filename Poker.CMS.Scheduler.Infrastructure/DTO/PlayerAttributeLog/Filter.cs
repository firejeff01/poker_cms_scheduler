namespace Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog
{
    public class Filter
    {
        public long? Uid { get; set; }
        public IEnumerable<long>? Uids { get; set; }
    }
}
