namespace ComponentFinder_API.Dtos;

public class ComponentDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Url { get; set; }
    public required decimal CurrentPrice { get; set; }
}