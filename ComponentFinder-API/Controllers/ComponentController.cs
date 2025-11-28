using ComponentFinder_API.Dtos;
using ComponentFinder_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComponentFinder_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComponentController(IComponentRepository componentRepository) 
    : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await componentRepository.GetComponents();

        return Ok(data);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var data = await componentRepository.GetComponentById(id);

        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Add(ComponentDto componentDto)
    {
        var result = await componentRepository.AddComponent(componentDto);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] ComponentDto component)
    {
        var result = await componentRepository.Update(component);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await componentRepository.Delete(id);
        return Ok();
    }
}