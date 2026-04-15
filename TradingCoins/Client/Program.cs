using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TradingCoins.Client;
using TradingCoins.Client.Abstraction;
using TradingCoins.Client.Hubs;
using TradingCoins.Client.Services;
using TradingCoins.Shared;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//Scoped
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<IBrowserService, BrowserService>();
builder.Services.AddScoped<IClipboardService, ClipboardService>();

builder.Services.AddScoped<ITradingClientService, TradingClientService>();

//Singleton
builder.Services.AddSingleton<IHubClient, HubClient>();

builder.Services.AddSingleton<IClientSettingsService, ClientSettingsService>();

builder.Services.AddSingleton<IClientWatchDogService, ClientWatchDogService>();

//Regitrations
builder.Services.AddSharedServices(builder.Configuration);

await builder.Build().RunAsync();