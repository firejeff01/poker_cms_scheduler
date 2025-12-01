using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Main.Api.Controllers
{
    [ApiController]
    [Route("api/cup-agent-profit")]
    [ApiExplorerSettings(GroupName = "scheduler")]
    public class CupAgentProfitController : ControllerBase
    {
        private readonly ICupAgentProfitService _service;
        public CupAgentProfitController(ICupAgentProfitService service) => _service = service;

        // 直接跑你指定的固定區間：2025-06-16 04:00:01 ~ 2025-06-16 05:00:00（當作 UTC）
        [HttpPost("run")]
        public async Task<IActionResult> Run()
        {
            var startUtc = new DateTime(2025, 9, 11, 7, 0, 1, DateTimeKind.Utc);
            var endUtc = new DateTime(2025, 9, 11, 8, 0, 0, DateTimeKind.Utc);

            await _service.GetCupAgentDataAsync();
            return Ok(new { message = $"done" });
        }
    }
}
