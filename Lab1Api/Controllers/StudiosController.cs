using Lab1Api.Dtos;
using Lab1Api.Entities;
using Lab1Api.Repositories.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Api.Controllers;

[ApiController]
[Route("api/studios")]
[Produces("application/json")]
public class StudiosController : ControllerBase
{
    private readonly IStudioRepository _studioRepository;
    private readonly IGameRepository _gameRepository;

    public StudiosController(IStudioRepository studioRepository, IGameRepository gameRepository)
    {
        _studioRepository = studioRepository;
        _gameRepository = gameRepository;
    }

    // GET: api/studios
    [HttpGet]
    [ProducesResponseType<IEnumerable<StudioOutputDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<StudioOutputDto>>> GetAll()
    {
        var studios = await _studioRepository.GetAllAsync();
        return Ok(studios.Select(s => s.ToOutputDto()));
    }

    // GET: api/studios/1
    [HttpGet("{id:int}")]
    [ProducesResponseType<StudioOutputDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudioOutputDto>> GetById(int id)
    {
        var studio = await _studioRepository.FindByIdAsync(id);
        if (studio is null)
            return NotFound($"Studio with ID {id} was not found.");

        return Ok(studio.ToOutputDto());
    }

    // POST: api/studios
    [HttpPost]
    [ProducesResponseType<StudioOutputDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StudioOutputDto>> Create([FromBody] StudioInputDto dto)
    {
        var studio = new Studio
        {
            Name = dto.Name.Trim(),
            Country = dto.Country.Trim(),
            FoundedYear = dto.FoundedYear
        };

        await _studioRepository.AddAsync(studio);
        return CreatedAtAction(nameof(GetById), new { id = studio.Id }, studio.ToOutputDto());
    }

    // PUT: api/studios/1
    [HttpPut("{id:int}")]
    [ProducesResponseType<StudioOutputDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudioOutputDto>> Update(int id, [FromBody] StudioInputDto dto)
    {
        var studio = await _studioRepository.FindByIdAsync(id);
        if (studio is null)
            return NotFound($"Studio with ID {id} was not found.");

        studio.Name = dto.Name.Trim();
        studio.Country = dto.Country.Trim();
        studio.FoundedYear = dto.FoundedYear;

        await _studioRepository.UpdateAsync(studio);
        return Ok(studio.ToOutputDto());
    }

    // DELETE: api/studios
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAll()
    {
        await _studioRepository.DeleteAllAsync();
        return NoContent();
    }

    // DELETE: api/studios/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById(int id)
    {
        var studio = await _studioRepository.FindByIdAsync(id);
        if (studio is null)
            return NotFound($"Studio with ID {id} was not found.");

        await _studioRepository.DeleteAsync(studio);
        return NoContent();
    }

    // GET: api/studios/1/games
    [HttpGet("{id:int}/games")]
    [ProducesResponseType<IEnumerable<GameOutputDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<GameOutputDto>>> GetStudioGames(int id)
    {
        if (!await _studioRepository.ExistsAsync(id))
            return NotFound($"Studio with ID {id} was not found.");

        var games = await _gameRepository.GetByStudioIdAsync(id);
        return Ok(games.Select(g => g.ToOutputDto()));
    }
}