using ComponentFinder_API.Dtos;
using ComponentFinder_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComponentFinder_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParseSettingsController(IParseSettingsRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await repository.GetDomainsWithTagsAsync();

        var result = data
            .Select(domain => new ParseSettingsDto
                { Domain = domain.Name, Tags = domain.DomainTags.Select(x => x.Tag.Name).ToArray() })
            .ToList();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ParseSettingsDto dto)
    {
        var success = await repository.AddParseSettingsAsync(dto);
        if (!success) return BadRequest("Invalid data");

        return Ok(new { Success = true });
    }
}