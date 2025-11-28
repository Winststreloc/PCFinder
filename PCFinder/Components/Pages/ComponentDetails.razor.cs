using Microsoft.AspNetCore.Components;
using PCFinder.Interfaces;
using PCFinder.Models;

namespace PCFinder.Components.Pages;

public partial class ComponentDetails(IComponentsApi componentsApi, IPriceHistoryApi priceHistoryApi) : ComponentBase
{
    private Component? _component = new();
    private List<PriceHistory> _priceHistory = [];
    private string _currentPriceFormatted = "Loading...";
    private string _lowestPriceFormatted = "Loading...";
    
    private bool _firstRender = true;
    
    [Parameter]
    public Guid Id { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_firstRender) return;

        _firstRender = false;
        _component = await componentsApi.GetComponentByIdAsync(Id);
        _priceHistory = (await priceHistoryApi.GetPriceHistoryAsync(_component.Id))?.ToList() ?? new();
    
        StateHasChanged();
    }
    
    private async Task SaveComponentAsync()
    {
        if (_component == null)
            return;
        

        await componentsApi.UpdateComponentAsync(_component);
        _currentPriceFormatted = FormatPrice(_component.CurrentPrice);
        _lowestPriceFormatted = FormatPrice(_component.LowestPrice);
        _component.LastUpdated = DateTime.UtcNow;

        StateHasChanged();
    }
    
    private static string FormatPrice(decimal price)
    {
        if (price <= 0)
        {
            return "N/A";
        }
        
        var dollarPrice = Math.Round(price / 3m, 2); 
        return $"{price:F2} BYN ({dollarPrice:F2} $)";
    }
}