using AutoMapper;
using Microsoft.AspNetCore.Components;
using PCFinder.Contract.Dtos;
using PCFinder.Interfaces;
using PCFinder.Models;

namespace PCFinder.Components.Pages;

public partial class Settings(IParseSettingsApi parseSettingsApi, IMapper mapper) : ComponentBase
{
    private ParseSetting[] _parseSettings = [];
    private bool _saved;
    private bool _firstRender = true;

    public ParseSetting SelectedParseSettings { get; set; } = new();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_firstRender) return;

        _firstRender = false;
        
        _parseSettings = await parseSettingsApi.GetAllAsync();
        
        StateHasChanged();
    }

    private async Task AddParseSettingsAsync()
    {
        if (SelectedParseSettings.IsEmpty()) return;

        var dto = new ParseSettingDto
        {
            Domain = SelectedParseSettings.Domain,
            Tags = SelectedParseSettings.TagsSplit.Split(','),
        };
        
        
        var result = await parseSettingsApi.AddAsync(dto);

        if (result)
        {
            _saved = true;
            SelectedParseSettings = new ParseSetting();
        }
        
        StateHasChanged();
    }
}