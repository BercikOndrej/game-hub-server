using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using GameHub.Domain.Records;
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

        [HttpGet]
        public async Task<ActionResult<ICollection<Game>>> GetAllGamesAsync(
            CancellationToken ct = default
        ) => Ok(await _service.GetAllGamesAsync(ct));

        [HttpGet("RawSql")]
        public async Task<ActionResult<ICollection<Game>>> GetAllGamesInTransactionAsync(
            CancellationToken ct = default
        ) => Ok(await _service.GetAllGamesInTransactionAsync(ct));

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

        [HttpGet("Pagination")]
        public async Task<ActionResult<PagedResult<Game>>> GetGamesPageAsync(
            [FromQuery] List<int> platformIds,
            [FromQuery] int? genreId,
            [FromQuery] string? search,
            [FromQuery] int page,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default
        ) => Ok(await _service.GetGamesPageAsync(platformIds, genreId, search, page, pageSize, ct));
    }
}
