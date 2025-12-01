using Microsoft.Extensions.Options;
using Poker.CMS.Scheduler.Shared.Settings;

namespace Poker.CMS.Scheduler.Shared.Helpers
{
    public class RoundTimeHelper
    {
        private readonly Migration _settings;

        public RoundTimeHelper(IOptions<AppSettings> options)
        {
            _settings = options.Value.Migration;
        }

        public (DateTime Start, DateTime End) GetRoundTime(
            bool useDefault = true,
            int startOffset = 0,
            int endOffset = 0,
            int roundEndMinute = 0)
        {
            var now = DateTime.Now;
            var currentHour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0, DateTimeKind.Local);

            if (useDefault)
            {
                startOffset = _settings.RoundStartOffsetHours;
                endOffset = _settings.RoundEndOffsetHours;
                roundEndMinute = _settings.RoundEndMinute;                
            }

            var endTime = currentHour.AddHours(-endOffset).AddMinutes(roundEndMinute);
            var startTime = endTime.AddHours(-startOffset).AddSeconds(1);
            return (startTime, endTime);
        }

        public (DateTime start, DateTime end) AlignDailyRange(DateTime end)
        {
            var alignedEnd = end;
            var alignedStart = alignedEnd.AddHours(-24).AddSeconds(1);
            return (alignedStart, alignedEnd);
        }
    }
}
