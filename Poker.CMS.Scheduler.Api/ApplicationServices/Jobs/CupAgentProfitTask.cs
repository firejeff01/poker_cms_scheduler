using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Jobs
{
    public class CupAgentProfitTask : IScheduledJob
    {
        private readonly ICupAgentProfitService _service;
        private readonly ILogger<CupAgentProfitTask> _logger;

        public CupAgentProfitTask(ICupAgentProfitService service, ILogger<CupAgentProfitTask> logger)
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
                await _service.GetCupAgentDataAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("CupAgentProfitTask failed", ex);
            }
        }
    }
}
