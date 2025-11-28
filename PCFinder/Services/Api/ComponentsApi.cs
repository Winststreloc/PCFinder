using AutoMapper;
using PCFinder.Abstract;
using PCFinder.Contract.Dtos;
using PCFinder.Interfaces;
using PCFinder.Interfaces.Http;
using PCFinder.Models;

namespace PCFinder.Services;

public class ComponentsApi(IHttpService http, IMapper mapper) : BaseApi(http), IComponentsApi
{
    private readonly IHttpService _http = http;
    protected override string BaseUrl => "api/component";

    public async Task<Component?> GetComponentByIdAsync(Guid id)
    {
        var result = await _http.GetAsync<Component>($"{BaseUrl}/{id}");

        return result.Data;
    }

    public async Task<List<Component>?> GetAllComponentsAsync()
    {
        var result = await _http.GetAsync<List<Component>?>(BaseUrl);

        return result.Data;
    }

    public async Task UpdateComponentAsync(Component component)
    {
        var componentDto = mapper.Map<ComponentDto>(component);

        var result = await _http.PutAsync<ComponentDto, bool>(BaseUrl, componentDto);
    }

    public async Task<Guid> AddComponentAsync(Component newComponent)
    {
        var componentDto = mapper.Map<ComponentDto>(newComponent);
        var response = await _http.PostAsync<ComponentDto, Guid>(BaseUrl, componentDto);

        return response.Data;
    }

    public async Task DeleteComponentAsync(Guid componentId)
    {
        await _http.DeleteAsync($"{BaseUrl}/{componentId}");
    }
}