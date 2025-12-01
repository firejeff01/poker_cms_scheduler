using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Main.Api.Controllers
{
    [ApiController]
    [Route("api/cup-player-profit")]
    [ApiExplorerSettings(GroupName = "scheduler")]
    public class CupPlayerProfitController : ControllerBase
    {
        private readonly ICupPlayerProfitService _service;
        public CupPlayerProfitController(ICupPlayerProfitService service) => _service = service;

        // 直接跑你指定的固定區間：2025-06-16 04:00:01 ~ 2025-06-16 05:00:00（當作 UTC）
        [HttpPost("run")]
        public async Task<IActionResult> Run()
        {
            var startUtc = new DateTime(2025, 9, 11, 7, 0, 1, DateTimeKind.Utc);
            var endUtc = new DateTime(2025, 9, 11, 8, 0, 0, DateTimeKind.Utc);

            await _service.GetCupPlayerDataAsync();
            return Ok(new { message = $"done" });
        }
    }
}
