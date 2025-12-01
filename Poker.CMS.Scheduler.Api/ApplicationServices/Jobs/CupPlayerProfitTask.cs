using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Jobs
{
    public class CupPlayerProfitTask : IScheduledJob
    {
        private readonly ICupPlayerProfitService _service;
        private readonly ILogger<CupPlayerProfitTask> _logger;

        public CupPlayerProfitTask(ICupPlayerProfitService service, ILogger<CupPlayerProfitTask> logger)
        {
            _logger = logger;
            _service = service;
        }

        /// <summary>
        /// Hangfire 會定時呼叫這個方法
        /// </summary>
        public async Task ExecuteAsync()
        {
            try
            {
                //運行定期排程
                await _service.GetCupPlayerDataAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("CupPlayerProfitTask failed", ex);
            }
        }
    }
}
