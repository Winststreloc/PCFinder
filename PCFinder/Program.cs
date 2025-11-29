using PCFinder.Components;
using PCFinder.Config;
using PCFinder.Interfaces;
using PCFinder.Interfaces.Http;
using PCFinder.Interfaces.Parsing;
using PCFinder.Services;
using PCFinder.Services.Api;
using PCFinder.Services.Parsing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();

builder.Services.AddSingleton<ITokenProvider, TokenProvider>();

builder.Services.AddHttpClient<IHttpService, HttpService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7030");
});

builder.Services.AddScoped<IParseSettingsApi, ParseSettingsApi>();
builder.Services.AddScoped<IComponentsApi, ComponentsApi>();
builder.Services.AddScoped<IPriceHistoryApi, PriceHistoryApi>();

builder.Services.AddSingleton<IBrowserService, BrowserService>();
builder.Services.AddScoped<IDomainResolver, DomainResolver>();
builder.Services.AddScoped<IHtmlLoader, HTMLLoader>();
builder.Services.AddScoped<IPriceParser, PriceParser>();
builder.Services.AddScoped<IPriceExtractor, PriceExtractor>();
builder.Services.AddScoped<IScraperService, ScraperService>();
builder.Services.AddScoped<ISelectorProvider, SelectorProvider>();

builder.Services.AddAutoMapper(o =>
{
    o.AddProfile<MappingProfile>();
});


var app = builder.Build();

var browserService = app.Services.GetRequiredService<IBrowserService>();
await browserService.InitializeAsync();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();