namespace ComponentFinder_API.Entities;

public class PriceHistory
{
    public required Guid Id { get; set; }
    public required Guid ComponentId { get; set; }
    public required decimal Price { get; set; }
    public required DateTimeOffset Date { get; set; }
    public required string Url { get; set; }
    
    public virtual Component Component { get; set; }
}