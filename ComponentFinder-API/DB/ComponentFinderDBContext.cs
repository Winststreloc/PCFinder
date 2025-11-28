using ComponentFinder_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComponentFinder_API.DB;

public class ComponentFinderDBContext(DbContextOptions<ComponentFinderDBContext> options) : DbContext(options)
{
    public virtual DbSet<Component> Components { get; set; }
    public virtual DbSet<Domain> Domains { get; set; }
    public virtual DbSet<Tag> Tags { get; set; }
    public virtual DbSet<DomainTag> DomainTags { get; set; }
    public virtual DbSet<PriceHistory> PriceHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain>()
            .HasMany(d => d.DomainTags)
            .WithOne(dt => dt.Domain)
            .HasForeignKey(dt => dt.DomainId);

        modelBuilder.Entity<Tag>()
            .HasMany(t => t.DomainTags)
            .WithOne(dt => dt.Tag)
            .HasForeignKey(dt => dt.TagId);
        
        modelBuilder.Entity<PriceHistory>()
            .HasOne(d => d.Component)
            .WithMany(dt => dt.PriceHistory)
            .HasForeignKey(d => d.ComponentId);
    }
}