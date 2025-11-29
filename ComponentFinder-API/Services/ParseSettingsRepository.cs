using System.Xml.Linq;
using ComponentFinder_API.DB;
using ComponentFinder_API.Dtos;
using ComponentFinder_API.Entities;
using ComponentFinder_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComponentFinder_API.Services;

public class ParseSettingsRepository(ComponentFinderDBContext context) : IParseSettingsRepository
{
    public Task<Domain?> GetDomain(string domain)
    {
        return context.Domains
            .AsNoTracking()
            .Include(x => x.DomainTags).ThenInclude(x => x.Tag)
            .FirstOrDefaultAsync(x => x.Name == domain);
    }

    public Task<List<Domain>> GetDomainsWithTagsAsync()
    {
        return context.Domains
            .AsNoTracking()
            .Include(x => x.DomainTags).ThenInclude(x => x.Tag)
            .ToListAsync();
    }

    public async Task<bool> AddParseSettingsAsync(ParseSettingsDto dto)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        var domain = new Domain
        {
            Id = Guid.NewGuid(),
            Name = dto.Domain,
        };

        context.Domains.Add(domain);
        foreach (var tagDto in dto.Tags)
        {
            var tag = new Tag
            {
                Id = Guid.NewGuid(),
                Name = tagDto,
            };
            
            context.Tags.Add(tag);
            var domainTag = new DomainTag
            {
                Id = Guid.NewGuid(),
                DomainId = domain.Id,
                TagId = tag.Id,
            };
            
            context.DomainTags.Add(domainTag);
        }
        
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        
        return true;
        
    }
}