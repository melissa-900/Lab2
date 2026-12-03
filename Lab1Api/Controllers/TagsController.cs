using Lab1Api.Dtos;
using Lab1Api.Entities;
using Lab1Api.Repositories.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Api.Controllers;

[ApiController]
[Route("api/tags")]
[Produces("application/json")]
public class TagsController : ControllerBase
{
    private readonly ITagRepository _tagRepository;
    private readonly IGameRepository _gameRepository;

    public TagsController(ITagRepository tagRepository, IGameRepository gameRepository)
    {
        _tagRepository = tagRepository;
        _gameRepository = gameRepository;
    }

    // GET: api/tags
    [HttpGet]
    [ProducesResponseType<IEnumerable<TagOutputDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TagOutputDto>>> GetAll()
    {
        var tags = await _tagRepository.GetAllAsync();
        return Ok(tags.Select(t => t.ToOutputDto()));
    }

    // GET: api/tags/1
    [HttpGet("{id:int}")]
    [ProducesResponseType<TagOutputDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TagOutputDto>> GetById(int id)
    {
        var tag = await _tagRepository.FindByIdAsync(id);
        if (tag is null)
            return NotFound($"Tag with ID {id} was not found.");

        return Ok(tag.ToOutputDto());
    }

    // POST: api/tags
    [HttpPost]
    [ProducesResponseType<TagOutputDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TagOutputDto>> Create([FromBody] TagInputDto dto)
    {
        var normalizedName = dto.Name.Trim();
        if (await _tagRepository.ExistsByNameAsync(normalizedName))
            return Conflict($"Tag '{normalizedName}' already exists.");

        var tag = new Tag
        {
            Name = normalizedName,
            Category = dto.Category.Trim()
        };

        await _tagRepository.AddAsync(tag);
        return CreatedAtAction(nameof(GetById), new { id = tag.Id }, tag.ToOutputDto());
    }

    // PUT: api/tags/1
    [HttpPut("{id:int}")]
    [ProducesResponseType<TagOutputDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TagOutputDto>> Update(int id, [FromBody] TagInputDto dto)
    {
        var tag = await _tagRepository.FindByIdAsync(id);
        if (tag is null)
            return NotFound($"Tag with ID {id} was not found.");

        var normalizedName = dto.Name.Trim();
        if (await _tagRepository.ExistsByNameAsync(normalizedName, excludeId: id))
            return Conflict($"Tag '{normalizedName}' already exists.");

        tag.Name = normalizedName;
        tag.Category = dto.Category.Trim();

        await _tagRepository.UpdateAsync(tag);
        return Ok(tag.ToOutputDto());
    }

    // DELETE: api/tags
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAll()
    {
        await _tagRepository.DeleteAllAsync();
        return NoContent();
    }

    // DELETE: api/tags/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById(int id)
    {
        var tag = await _tagRepository.FindByIdAsync(id);
        if (tag is null)
            return NotFound($"Tag with ID {id} was not found.");

        await _tagRepository.DeleteAsync(tag);
        return NoContent();
    }

    // GET: api/tags/1/games
    [HttpGet("{id:int}/games")]
    [ProducesResponseType<IEnumerable<GameOutputDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<GameOutputDto>>> GetTagGames(int id)
    {
        if (!await _tagRepository.ExistsAsync(id))
            return NotFound($"Tag with ID {id} was not found.");

        var games = await _gameRepository.GetByTagIdAsync(id);
        return Ok(games.Select(g => g.ToOutputDto()));
    }
}