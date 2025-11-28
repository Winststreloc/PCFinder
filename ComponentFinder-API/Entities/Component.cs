namespace ComponentFinder_API.Entities;

public class Component
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Url { get; set; }
    public required decimal CurrentPrice { get; set; }
    public required decimal LowestPrice { get; set; }
    public required DateTimeOffset LastUpdated { get; set; }
    
    public ICollection<PriceHistory> PriceHistory  { get; set; } = new HashSet<PriceHistory>();
}