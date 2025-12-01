using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Jobs
{
    public class PlayerHighProfitTask : IScheduledJob
    {
        private readonly IPlayerHighProfitService _service;
        private readonly ILogger<PlayerHighProfitTask> _logger;

        public PlayerHighProfitTask(IPlayerHighProfitService service, ILogger<PlayerHighProfitTask> logger)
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
                await _service.UpdatePlayerHighProfitAsync(startTime, endTime);
            }
            catch (Exception ex)
            {
                throw new Exception("PlayerHighProfitTask failed", ex);
            }
        }
    }
}
