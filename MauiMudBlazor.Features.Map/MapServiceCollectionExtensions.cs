using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MauiMudBlazor.Features.Map;

public static class MapServiceCollectionExtensions
{
    public static IServiceCollection AddMapFeature(this IServiceCollection services)
    {
        services.AddScoped<IMapPlaceRepository, MapPlaceRepository>();
        services.AddScoped<IMapTripRepository, MapTripRepository>();
        services.AddScoped<IMapPlaceService, MapPlaceService>();
        services.AddScoped<IMapTripService, MapTripService>();
        services.AddScoped<IMapImportService, MapImportService>();
        services.AddScoped<IMapExportService, MapExportService>();
        return services;
    }
}
