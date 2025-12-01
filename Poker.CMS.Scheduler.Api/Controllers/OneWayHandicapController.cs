using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Main.Api.Controllers
{
    [ApiController]
    [Route("api/one_way_handicap")]
    [ApiExplorerSettings(GroupName = "scheduler")]
    public class OneWayHandicapController : ControllerBase
    {
        private readonly IOneWayHandicapService _service;
        public OneWayHandicapController(IOneWayHandicapService service) => _service = service;

        // 直接跑你指定的固定區間：2025-06-16 04:00:01 ~ 2025-06-16 05:00:00（當作 UTC）
        [HttpPost("run")]
        public async Task<IActionResult> Run()
        {
            var startUtc = new DateTime(2025, 9, 10, 7, 0, 1, DateTimeKind.Utc);
            var endUtc = new DateTime(2025, 9, 11, 8, 0, 0, DateTimeKind.Utc);

            await _service.UpdateOneWayHandicapAsync();
            return Ok(new { message = $"done: [{startUtc:o} ~ {endUtc:o}]" });
        }
    }
}
