namespace Lab1Api.Entities;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "User Tag";

    public List<Game> Games { get; set; } = [];
}