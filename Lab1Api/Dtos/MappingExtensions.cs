using Lab1Api.Entities;

namespace Lab1Api.Dtos;

public static class MappingExtensions
{
    public static StudioOutputDto ToOutputDto(this Studio studio) => new()
    {
        Id = studio.Id,
        Name = studio.Name,
        Country = studio.Country,
        FoundedYear = studio.FoundedYear
    };

    public static TagOutputDto ToOutputDto(this Tag tag) => new()
    {
        Id = tag.Id,
        Name = tag.Name,
        Category = tag.Category
    };

    public static GameOutputDto ToOutputDto(this Game game) => new()
    {
        Id = game.Id,
        Title = game.Title,
        ReleaseYear = game.ReleaseYear,
        Rating = game.Rating,
        StudioIds = game.Studios.Select(s => s.Id).OrderBy(id => id).ToList(),
        TagIds = game.Tags.Select(t => t.Id).OrderBy(id => id).ToList()
    };
}