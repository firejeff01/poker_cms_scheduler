using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.Controllers
{
    [ApiController]
    [Route("api/player-level")]
    [ApiExplorerSettings(GroupName = "scheduler")]
    public class PlayerLevelController : ControllerBase
    {
        private readonly IPlayerLevelService _service;
        public PlayerLevelController(IPlayerLevelService service)
        {
            _service = service;
        }

        [HttpPost("job")]
        public async Task<IActionResult> Run()
        {
            await _service.UpdatePlayerLevelLogAsync();
            return Ok();
        }
    }
}
