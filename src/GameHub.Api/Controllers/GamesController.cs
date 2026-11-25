using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GameHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly ILogger<GamesController> _logger;
        private readonly IGameService _service;

        public GamesController(ILogger<GamesController> logger, IGameService service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Game>> GetGameAsync(int id, CancellationToken ct = default)
        {
            var game = await _service.GetGameAsync(id, ct);
            if (game is null)
            {
                _logger.LogWarning($"Game with {id} not found");
                return NotFound($"Game with {id} not found");
            }

            return Ok(game);
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<Game>>> GetGamesAsync(
            CancellationToken ct = default
        ) => Ok(await _service.GetGamesAsync(ct));
    }
}
