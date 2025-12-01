using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.Controllers
{
    [ApiController]
    [Route("api/all-in")]
    [ApiExplorerSettings(GroupName = "scheduler")]
    public class AllInController : ControllerBase
    {
        private readonly IAllinService _service;
        public AllInController(IAllinService service) => _service = service;

        [HttpPost("job")]
        public async Task<IActionResult> Run()
        {
            await _service.GetAllinAnomalousPlayersAsync();
            return Ok();
        }
    }
}
