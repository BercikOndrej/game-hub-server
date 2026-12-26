using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GameHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenresController : ControllerBase
{
    private readonly ILogger<GenresController> _logger;
    private readonly IGenreService _service;

    public GenresController(ILogger<GenresController> logger, IGenreService service)
    {
        _logger = logger;
        _service = service;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Genre>> GetGenreAsync(int id, CancellationToken ct = default)
    {
        var genre = await _service.GetGenreAsync(id, ct);

        if (genre is null)
        {
            _logger.LogWarning("Genre with id {GenreId} not found", id);
            return NotFound($"Genre with id {id} not found");
        }

        return Ok(genre);
    }

    [HttpGet]
    public async Task<ActionResult<ICollection<Genre>>> GetGenresAsync(
        CancellationToken ct = default
    ) => Ok(await _service.GetGenresAsync(ct));
}
