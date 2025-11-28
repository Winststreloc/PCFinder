namespace ComponentFinder_API.Entities;

public class Domain
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }

    public ICollection<DomainTag> DomainTags { get; set; } = new HashSet<DomainTag>();
}