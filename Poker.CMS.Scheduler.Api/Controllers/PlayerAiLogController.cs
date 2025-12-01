using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Main.Api.Controllers
{
    [ApiController]
    [Route("api/player-ai-log")]
    [ApiExplorerSettings(GroupName = "scheduler")]
    public class PlayerAiLogController : ControllerBase
    {
        private readonly IPlayerAiLogService _service;
        public PlayerAiLogController(IPlayerAiLogService service) => _service = service;

        // 直接跑你指定的固定區間：2025-06-16 04:00:01 ~ 2025-06-16 05:00:00（當作 UTC）
        [HttpPost("run")]
        public async Task<IActionResult> Run()
        {
            var startUtc = new DateTime(2025, 9, 9, 01, 0, 1, DateTimeKind.Utc);
            var endUtc = new DateTime(2025, 9, 10, 01, 0, 0, DateTimeKind.Utc);

            await _service.UpdatePlayerAiLogAsync(startUtc, endUtc);
            return Ok(new { message = $"done: [{startUtc:o} ~ {endUtc:o}]" });
        }
    }
}
