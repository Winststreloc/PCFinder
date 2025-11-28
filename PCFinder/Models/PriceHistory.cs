namespace PCFinder.Models;

public class PriceHistory
{
    public Guid ComponentId { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
    public string Url { get; set; }
}