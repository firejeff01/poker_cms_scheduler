namespace Poker.CMS.Scheduler.Shared.Settings
{
    public class Hangfire
    {
        public string Account { get; set; }

        public string Password { get; set; }

        public bool StartServer { get; set; }

        public string Timezone { get; set; }
    }
}
