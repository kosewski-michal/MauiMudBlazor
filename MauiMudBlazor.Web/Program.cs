using MauiMudBlazor.Web.Components;
using MauiMudBlazor.Web;
using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Services.Interfaces;
using MauiMudBlazor.UI;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var outputWebRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
var outputWebRootProvider = new PhysicalFileProvider(outputWebRoot);
builder.Environment.WebRootFileProvider = new CompositeFileProvider(
    builder.Environment.WebRootFileProvider,
    outputWebRootProvider);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var appDataDirectory = builder.Configuration["AppDataDirectory"];
if (string.IsNullOrWhiteSpace(appDataDirectory))
    appDataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");

builder.Services.AddMauiMudBlazorCore(appDataDirectory, serverSide: true);
builder.Services.AddSingleton<ILocalNotificationService, WebLocalNotificationService>();
builder.Services.AddScoped<IAppPlatformCapabilities, WebAppPlatformCapabilities>();
builder.Services.AddScoped<IAppVersionInfo, WebAppVersionInfo>();
builder.Services.AddScoped<IFileDownloadService, WebFileDownloadService>();
builder.Services.AddScoped<IAudioService, WebAudioService>();
builder.Services.AddScoped<IMapImportFileAccess, UnsupportedMapImportFileAccess>();

var app = builder.Build();
app.Lifetime.ApplicationStopped.Register(outputWebRootProvider.Dispose);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(AppRouteAssemblies.Get().ToArray())
    .AddInteractiveServerRenderMode();

await app.Services.GetRequiredService<AppDbInitializer>().MigrateAsync();

app.Run();
