using PCFinder.Interfaces;
using PCFinder.Models;

namespace PCFinder.Components.Pages;

public partial class Home(IComponentsApi componentsApi, IPriceHistoryApi priceHistoryApi)
{
    private List<Component>? _components;
    private Component _newComponent = new();
    private bool _isAdding;
    private string _addError = "";

    protected override async Task OnInitializedAsync()
    {
        await LoadComponents();
    }

    private async Task LoadComponents()
    {
        _components = await componentsApi.GetAllComponentsAsync();
        StateHasChanged();
    }

    private async Task UpdatePrice(Component component)
    {
        component.CurrentPrice = -1; // Use -1 to indicate loading
        StateHasChanged();

        var priceResult = await ScraperService.GetPriceAsync(component.Url);
        var newPrice = priceResult ?? 0;

        if (newPrice > 0)
        {
            component.CurrentPrice = newPrice;
            component.LastUpdated = DateTime.Now;

            if (newPrice < component.LowestPrice || component.LowestPrice == 0)
            {
                component.LowestPrice = newPrice;
            }

            await componentsApi.UpdateComponentAsync(component);

            var priceHistory = new PriceHistory
            {
                ComponentId = component.Id,
                Price = newPrice,
                Date = DateTime.Now,
                Url = component.Url
            };

            await priceHistoryApi.AddPriceHistoryAsync(priceHistory);
        }
        else
        {
            var originalComponent = await componentsApi.GetComponentByIdAsync(component.Id);
            if (originalComponent != null)
            {
                component.CurrentPrice = originalComponent.CurrentPrice;
            }
        }

        await LoadComponents();
    }

    private async Task Remove(Component component)
    {
        await componentsApi.DeleteComponentAsync(component.Id);

        await LoadComponents();
    }

    private async Task AddCustomComponent()
    {
        if (string.IsNullOrWhiteSpace(_newComponent.Name) ||
            string.IsNullOrWhiteSpace(_newComponent.Type) ||
            string.IsNullOrWhiteSpace(_newComponent.Url))
            return;

        _isAdding = true;
        _addError = "";
        StateHasChanged();

        try
        {

            var priceResult = await ScraperService.GetPriceAsync(_newComponent.Url);
            var price = priceResult ?? 0;

            if (price > 0)
            {
                
                _newComponent.LastUpdated = DateTime.Now;
                _newComponent.CurrentPrice = -1; // Indicate loading
                _newComponent.LowestPrice = 0;

                _newComponent.CurrentPrice = price;
                _newComponent.LowestPrice = price;
                await componentsApi.UpdateComponentAsync(_newComponent);
                
                var componentId = await componentsApi.AddComponentAsync(_newComponent);
                _newComponent.Id = componentId;
            }
            else
            {
                _newComponent.CurrentPrice = 0; // Set to 0 if scraping failed
                await componentsApi.UpdateComponentAsync(_newComponent);
                _addError = "Component added, but failed to retrieve price. You can try updating the price later.";
            }

            // Reset form
            _newComponent = new Component();

            await LoadComponents();
        }
        catch (Exception ex)
        {
            _addError = $"Error adding component: {ex.Message}";
        }
        finally
        {
            _isAdding = false;
            StateHasChanged();
        }
    }

    private static string FormatPrice(decimal price)
    {
        if (price <= 0)
        {
            return "N/A";
        }

        var dollarPrice = Math.Round(price / 3, 2);

        return $"{price:F2} BYN ({dollarPrice:F2} $)";
    }

    private static string Delta(decimal price1, decimal price2)
    {
        var delta = price1 - price2;

        if (delta == 0)
        {
            return $"{delta}";
        }

        return delta > 0 ? $"{delta}🔺" : $"{delta}⬆🔽";
    }
}