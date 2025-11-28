using AutoMapper;
using PCFinder.Abstract;
using PCFinder.Contract.Dtos;
using PCFinder.Interfaces;
using PCFinder.Interfaces.Http;
using PCFinder.Models;

namespace PCFinder.Services;

public class PriceHistoryApi(IHttpService http, IMapper mapper) : BaseApi(http), IPriceHistoryApi
{
    protected override string BaseUrl => "api/priceHistory";
    private readonly IHttpService _http = http;

    public async Task<List<PriceHistory>> GetPriceHistoryAsync(Guid componentId)
    {
        var response = await _http.GetAsync<List<PriceHistoryDto>>($"{BaseUrl}/{componentId}");
        
        var result = mapper.Map<List<PriceHistory>>(response.Data);
        
        return result;
    }

    public async Task AddPriceHistoryAsync(PriceHistory priceHistory)
    {
        var priceHistoryDto = mapper.Map<PriceHistoryDto>(priceHistory);
        await _http.PostAsync<PriceHistoryDto, bool>(BaseUrl, priceHistoryDto);
    }
}