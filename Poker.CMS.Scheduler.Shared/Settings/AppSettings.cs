namespace Poker.CMS.Scheduler.Shared.Settings
{
    public class AppSettings
    {
        public Urls Urls { get; set; } = new Urls();

        public bool IsDevelopment { get; set; }

        public ConnectionStrings ConnectionStrings { get; set; }

        public Migration Migration { get; set; }

        public Hangfire Hangfire { get; set; }

        public Telegram telegram { get; set; }

    }
}
