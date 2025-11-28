using ComponentFinder_API.Dtos;
using ComponentFinder_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComponentFinder_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceHistoryController(IPriceHistoryRepository repository) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAllHistoryById(Guid id)
    {
        var result = await repository.GetHistoryByComponentId(id);
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddPriceHistory([FromBody]PriceHistoryDto priceHistoryDto)
    {
        var result = await repository.AddPriceHistory(priceHistoryDto);
        return Ok(result);
    }
}