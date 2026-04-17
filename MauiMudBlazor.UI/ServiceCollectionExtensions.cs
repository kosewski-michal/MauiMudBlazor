using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Astronomy.Services.Implementations;
using MauiMudBlazor.Features.Astronomy.Services.Interfaces;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Features.Dashboard.Services;
using MauiMudBlazor.Features.Map;
using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Features.Notes.Services;
using MauiMudBlazor.Features.Summary.Services;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Services;
using MauiMudBlazor.Services.Notifications;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;

namespace MauiMudBlazor.UI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMauiMudBlazorCore(
        this IServiceCollection services,
        string appDataDirectory,
        bool serverSide = false)
    {
        Directory.CreateDirectory(appDataDirectory);
        var dbPath = Path.Combine(appDataDirectory, "app.db");

        services.AddDbContext<AppDbContext>(
            options => options.UseSqlite($"Data Source={dbPath}"),
            optionsLifetime: ServiceLifetime.Singleton);
        services.AddDbContextFactory<AppDbContext>(
            options => options.UseSqlite($"Data Source={dbPath}"),
            lifetime: ServiceLifetime.Singleton);
        services.AddSingleton<AppDbInitializer>();

        if (serverSide)
            services.AddSingleton<ITagRepository, TagRepository>();
        else
            services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ITagCategoryRepository, TagCategoryRepository>();
        services.AddScoped<ITodoRepository, TodoRepository>();
        services.AddScoped<ITodoService, TodoService>();
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<INoteService, NoteService>();
        services.AddScoped<ICalendarEventRepository, CalendarEventRepository>();
        services.AddScoped<ICalendarEventService, CalendarEventService>();
        services.AddScoped<ICalendarDialogService, CalendarDialogService>();
        services.AddScoped<IGlobalDialogService, GlobalDialogService>();
        services.AddScoped<IQuickSearchService, QuickSearchService>();
        services.AddScoped<IQuickSearchDialogService, QuickSearchDialogService>();
        services.AddScoped<ITodoFilteringService, TodoFilteringService>();
        services.AddScoped<INoteFilteringService, NoteFilteringService>();
        services.AddScoped<INoteDialogService, NoteDialogService>();
        services.AddScoped<ITodoDialogService, TodoDialogService>();
        services.AddScoped<IMicroHabitRepository, MicroHabitRepository>();
        services.AddScoped<IMicroHabitService, MicroHabitService>();
        services.AddScoped<IMicroHabitRenewalService, MicroHabitRenewalService>();
        services.AddScoped<IMicroHabitDialogService, MicroHabitDialogService>();
        services.AddScoped<IMicroHabitFilteringService, MicroHabitFilteringService>();
        services.AddScoped<ICalendarTitleService, CalendarTitleService>();

        services.AddScoped<NotificationScheduler>();
        services.AddScoped<NotificationSyncService>();
        services.AddScoped<NotificationDeliveryService>();
        services.AddScoped<NotificationTestService>();

        services.AddScoped<DailyPlanDataService>();
        services.AddScoped<DailyPlanNavigationService>();
        services.AddScoped<DailyPlanDialogService>();
        services.AddScoped<BasicCountsCalculator>();
        services.AddScoped<TagDistributionCalculator>();
        services.AddScoped<PriorityDistributionCalculator>();
        services.AddScoped<DayOfWeekDistributionCalculator>();
        services.AddScoped<EventTimeDistributionCalculator>();
        services.AddScoped<WeeklyMonthlyCountsCalculator>();
        services.AddScoped<SummaryDataService>();
        services.AddScoped<DashboardDataService>();

        services.AddSingleton<IAstronomyService, AstronomyService>();
        services.AddHttpClient<IOpenMeteoWeatherService, OpenMeteoWeatherService>();
        services.AddMapFeature();
        services.AddHttpClient<IMapRoutingService, MapRoutingService>();

        services.AddMudServices();
        services.AddSingleton<ITagColorService, TagColorService>();
        services.AddSingleton<IAppSettingsService>(provider =>
            new AppSettingsService(
                provider.GetRequiredService<ITagColorService>(),
                provider.GetRequiredService<IServiceScopeFactory>(),
                appDataDirectory));

        if (serverSide)
        {
            services.AddScoped<DarkModeService>();
            services.AddScoped<NavCenterTextService>();
            services.AddScoped<ITestBannerStateService, TestBannerStateService>();
        }
        else
        {
            services.AddSingleton<DarkModeService>();
            services.AddSingleton<NavCenterTextService>();
            services.AddSingleton<ITestBannerStateService, TestBannerStateService>();
        }

        return services;
    }
}
