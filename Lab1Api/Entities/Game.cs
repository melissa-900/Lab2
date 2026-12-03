namespace Lab1Api.Entities;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }

    public List<Studio> Studios { get; set; } = [];
    public List<Tag> Tags { get; set; } = [];
}