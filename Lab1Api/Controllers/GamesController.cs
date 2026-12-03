using Lab1Api.Dtos;
using Lab1Api.Entities;
using Lab1Api.Repositories.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Api.Controllers;

[ApiController]
[Route("api/games")]
[Produces("application/json")]
public class GamesController : ControllerBase
{
    private readonly IGameRepository _gameRepository;
    private readonly IStudioRepository _studioRepository;
    private readonly ITagRepository _tagRepository;

    public GamesController(
        IGameRepository gameRepository,
        IStudioRepository studioRepository,
        ITagRepository tagRepository)
    {
        _gameRepository = gameRepository;
        _studioRepository = studioRepository;
        _tagRepository = tagRepository;
    }

    // GET: api/games
    [HttpGet]
    [ProducesResponseType<IEnumerable<GameOutputDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<GameOutputDto>>> GetAll()
    {
        var games = await _gameRepository.GetAllWithDetailsAsync();
        return Ok(games.Select(g => g.ToOutputDto()));
    }

    // GET: api/games/1
    [HttpGet("{id:int}")]
    [ProducesResponseType<GameOutputDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameOutputDto>> GetById(int id)
    {
        var game = await _gameRepository.FindByIdWithDetailsAsync(id);
        if (game is null)
            return NotFound($"Game with ID {id} was not found.");

        return Ok(game.ToOutputDto());
    }

    // POST: api/games
    [HttpPost]
    [ProducesResponseType<GameOutputDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameOutputDto>> Create([FromBody] GameInputDto dto)
    {
        var studios = await _studioRepository.FindByIdsAsync(dto.StudioIds);
        var missingStudioIds = dto.StudioIds.Except(studios.Select(s => s.Id)).ToList();
        if (missingStudioIds.Count > 0)
            return NotFound($"Studios not found for IDs: {string.Join(", ", missingStudioIds)}.");

        var tags = await _tagRepository.FindByIdsAsync(dto.TagIds);
        var missingTagIds = dto.TagIds.Except(tags.Select(t => t.Id)).ToList();
        if (missingTagIds.Count > 0)
            return NotFound($"Tags not found for IDs: {string.Join(", ", missingTagIds)}.");

        var game = new Game
        {
            Title = dto.Title.Trim(),
            ReleaseYear = dto.ReleaseYear,
            Rating = dto.Rating,
            Studios = studios,
            Tags = tags
        };

        await _gameRepository.AddAsync(game);
        return CreatedAtAction(nameof(GetById), new { id = game.Id }, game.ToOutputDto());
    }

    // PUT: api/games/1
    [HttpPut("{id:int}")]
    [ProducesResponseType<GameOutputDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameOutputDto>> Update(int id, [FromBody] GameInputDto dto)
    {
        var game = await _gameRepository.FindByIdWithDetailsAsync(id);
        if (game is null)
            return NotFound($"Game with ID {id} was not found.");

        var studios = await _studioRepository.FindByIdsAsync(dto.StudioIds);
        var missingStudioIds = dto.StudioIds.Except(studios.Select(s => s.Id)).ToList();
        if (missingStudioIds.Count > 0)
            return NotFound($"Studios not found for IDs: {string.Join(", ", missingStudioIds)}.");

        var tags = await _tagRepository.FindByIdsAsync(dto.TagIds);
        var missingTagIds = dto.TagIds.Except(tags.Select(t => t.Id)).ToList();
        if (missingTagIds.Count > 0)
            return NotFound($"Tags not found for IDs: {string.Join(", ", missingTagIds)}.");

        game.Title = dto.Title.Trim();
        game.ReleaseYear = dto.ReleaseYear;
        game.Rating = dto.Rating;

        game.Studios.Clear();
        game.Studios.AddRange(studios);

        game.Tags.Clear();
        game.Tags.AddRange(tags);

        await _gameRepository.UpdateAsync(game);
        return Ok(game.ToOutputDto());
    }

    // DELETE: api/games
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAll()
    {
        await _gameRepository.DeleteAllAsync();
        return NoContent();
    }

    // DELETE: api/games/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById(int id)
    {
        var game = await _gameRepository.FindByIdAsync(id);
        if (game is null)
            return NotFound($"Game with ID {id} was not found.");

        await _gameRepository.DeleteAsync(game);
        return NoContent();
    }

    // GET: api/games/3/studios
    [HttpGet("{id:int}/studios")]
    [ProducesResponseType<IEnumerable<StudioOutputDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<StudioOutputDto>>> GetGameStudios(int id)
    {
        var game = await _gameRepository.FindByIdWithDetailsAsync(id);
        if (game is null)
            return NotFound($"Game with ID {id} was not found.");

        return Ok(game.Studios.Select(s => s.ToOutputDto()));
    }

    // GET: api/games/1/tags
    [HttpGet("{id:int}/tags")]
    [ProducesResponseType<IEnumerable<TagOutputDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<TagOutputDto>>> GetGameTags(int id)
    {
        var game = await _gameRepository.FindByIdWithDetailsAsync(id);
        if (game is null)
            return NotFound($"Game with ID {id} was not found.");

        return Ok(game.Tags.Select(t => t.ToOutputDto()));
    }
}