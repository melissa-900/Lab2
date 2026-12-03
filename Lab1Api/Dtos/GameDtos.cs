namespace Lab1Api.Dtos;

public class GameInputDto
{
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public List<int> StudioIds { get; set; } = [];
    public List<int> TagIds { get; set; } = [];
}

public class GameOutputDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public List<int> StudioIds { get; set; } = [];
    public List<int> TagIds { get; set; } = [];
}