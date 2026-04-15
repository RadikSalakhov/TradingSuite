using Serilog;
using TradingCoins.Server.Hubs;
using TradingCoins.Server.WorkerHandlers;
using TradingCoins.Server.Workers;
using TradingCoins.Shared;
using TradingCoins.Application;
using TradingCoins.Infrastructure;
using TradingCoins.Persistence;
using TradingCoins.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var corsPolicyName = "signalrhub-cors-policy";

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService();

var logger = new LoggerConfiguration()
  .ReadFrom.Configuration(builder.Configuration)
  .Enrich.FromLogContext()
  .CreateLogger();
builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName,
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
            .AllowAnyHeader();
        });
});

builder.Services.AddRateLimiter(options =>
{
    // Strict limit on the authentication endpoint — 5 attempts per minute per IP
    options.AddFixedWindowLimiter("auth", o =>
    {
        o.PermitLimit = 5;
        o.Window = TimeSpan.FromMinutes(1);
        o.QueueLimit = 0;
    });

    // General limit on all other API endpoints — 60 requests per minute per IP
    options.AddFixedWindowLimiter("api", o =>
    {
        o.PermitLimit = 60;
        o.Window = TimeSpan.FromMinutes(1);
        o.QueueLimit = 0;
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddSharedServices(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPersistenceServices(builder.Configuration);

builder.Services.AddSingleton<IWorkerHandler, WorkerHandler>();

builder.Services.AddHostedService<CommonWorker>();
builder.Services.AddHostedService<CoinGeckoWorker>();
builder.Services.AddHostedService<JupiterWorker>();
builder.Services.AddHostedService<NotificationsHubWorker>();
builder.Services.AddHostedService<SolnetWorker>();
builder.Services.AddHostedService<TradingWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.UseRouting();

app.UseCors(corsPolicyName);

app.MapRazorPages();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.MapHub<NotificationsHub>("/hub");

//Apply last migrations
using (var scope = app.Services.CreateScope())
{
    var dataContext = scope.ServiceProvider.GetRequiredService<DataContext>();
    dataContext.Database.Migrate();
}

app.Run();