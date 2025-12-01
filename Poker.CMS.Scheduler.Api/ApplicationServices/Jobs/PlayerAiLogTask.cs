using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Jobs
{
    public class PlayerAiLogTask : IScheduledJob
    {
        private readonly IPlayerAiLogService _service;
        private readonly ILogger<PlayerAiLogTask> _logger;

        public PlayerAiLogTask(IPlayerAiLogService service, ILogger<PlayerAiLogTask> logger)
        {
            _logger = logger;
            _service = service;
        }

        /// <summary>
        /// Hangfire 會定時呼叫這個方法
        /// </summary>
        public async Task ExecuteAsync()
        {
            var now = DateTime.Now;
            var endTime = new DateTime(
                now.Year,
                now.Month,
                now.Day,
                now.Hour,
                0,  // 分
                0   // 秒
            ); 
            var startTime = endTime.AddHours(-24).AddSeconds(1);

            try
            {
                await _service.UpdatePlayerAiLogAsync(startTime, endTime);
            }
            catch (Exception ex)
            {
                throw new Exception("PlayerAiLogTask failed", ex);
            }
        }
    }
}
