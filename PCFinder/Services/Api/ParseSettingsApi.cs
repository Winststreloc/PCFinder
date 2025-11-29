using AutoMapper;
using PCFinder.Abstract;
using PCFinder.Contract;
using PCFinder.Contract.Dtos;
using PCFinder.Interfaces;
using PCFinder.Interfaces.Http;
using PCFinder.Models;

namespace PCFinder.Services.Api;

public class ParseSettingsApi(IHttpService http, IMapper mapper) : BaseApi(http), IParseSettingsApi
{
    private readonly IHttpService _http = http;
    protected override string BaseUrl => "api/parsesettings";

    public async Task<ParseSetting[]> GetAllAsync()
    {
        var response = await _http.GetAsync<ParseSettingDto[]>(BaseUrl);

        var result = mapper.Map<ParseSetting[]>(response.Data);
        
        return result;
    }

    public async Task<bool> AddAsync(ParseSettingDto setting)
    {
        var result = await _http.PostAsync<ParseSettingDto, ApiResult>(BaseUrl, setting);
        
        return result.Success;
    }

    public async Task<ParseSetting> GetByDomain(string domain)
    {
        var response = await _http.GetAsync<ParseSettingDto>($"{BaseUrl}/d/{domain}");
        
        var result = mapper.Map<ParseSetting>(response.Data);
        
        return result;
    }
}