namespace Lab1Api.Dtos;

public class TagInputDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "User Tag";
}

public class TagOutputDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}