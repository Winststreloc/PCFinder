namespace PCFinder.Contract.Dtos;

public class ComponentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? Url { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal LowestPrice { get; set; }
    public string Source { get; set; }
}