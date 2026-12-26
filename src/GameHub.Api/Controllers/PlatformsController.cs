using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GameHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlatformsController : ControllerBase
    {
        private readonly ILogger<PlatformsController> _logger;
        private readonly IPlatformService _service;

        public PlatformsController(ILogger<PlatformsController> logger, IPlatformService service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<Platform>>> GetPlatformsAsync(
            CancellationToken ct = default
        ) => Ok(await _service.GetPlatformsAsync(ct));

        [HttpGet("{id}")]
        public async Task<ActionResult<Platform>> GetPlatformAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var platform = await _service.GetPlatformAsync(id, ct);

            if (platform is null)
            {
                _logger.LogWarning($"Platform with id {id} not found");
                return NotFound($"Platform with id {id} not found");
            }
            return Ok(platform);
        }
    }
}
