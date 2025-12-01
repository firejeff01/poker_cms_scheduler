namespace Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2
{
    public class ScheduledTask
    {
        public int Id { get; set; }
        public string TaskName { get; set; }
        public string CronExpression { get; set; }
        public bool Status { get; set; }
        public string Description { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}
