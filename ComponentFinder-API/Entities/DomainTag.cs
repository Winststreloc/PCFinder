namespace ComponentFinder_API.Entities;

public class DomainTag
{
    public required Guid Id { get; set; }
    public required Guid DomainId { get; set; }
    public required Guid TagId { get; set; }

    public virtual Tag Tag { get; set; }
    public virtual Domain Domain { get; set; }
}