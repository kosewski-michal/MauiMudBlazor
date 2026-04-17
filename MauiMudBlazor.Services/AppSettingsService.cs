using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Models;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MauiMudBlazor.Services;

public class AppSettingsService : IAppSettingsService
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _appDataPath;
    private readonly string _settingsFilePath;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ITagColorService _tagColorService;
    private bool _soundEnabled;
    private bool _isDevMode;
    private AppUiLanguage _uiLanguage = AppUiLanguage.Polish;
    private TimeSpan _defaultNotificationTime = TimeSpan.FromHours(6);
    private TimeSpan _advanceNotificationTime = TimeSpan.FromHours(18);
    private GeoLocation _geoLocation = new();

    public AppSettingsService(ITagColorService tagColorService, IServiceScopeFactory scopeFactory, string appDataPath)
    {
        _tagColorService = tagColorService;
        _scopeFactory = scopeFactory;
        _appDataPath = appDataPath;
        _settingsFilePath = Path.Combine(_appDataPath, "app_settings.json");
        LoadSettings();
    }

    public event EventHandler? SettingsChanged;

    public bool SoundEnabled
    {
        get => _soundEnabled;
        set
        {
            if (_soundEnabled == value) return;
            _soundEnabled = value;
            SaveSettings();
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsDevMode
    {
        get => _isDevMode;
        set
        {
            if (_isDevMode == value) return;
            _isDevMode = value;
            SaveSettings();
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public AppUiLanguage UiLanguage
    {
        get => _uiLanguage;
        set
        {
            if (_uiLanguage == value) return;
            _uiLanguage = value;
            ApplyUiLanguage(_uiLanguage);
            SaveSettings();
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public TimeSpan DefaultNotificationTime
    {
        get => _defaultNotificationTime;
        set
        {
            var clamped = ClampTimeOfDay(value);
            if (_defaultNotificationTime == clamped) return;
            _defaultNotificationTime = clamped;
            SaveSettings();
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public TimeSpan AdvanceNotificationTime
    {
        get => _advanceNotificationTime;
        set
        {
            var clamped = ClampTimeOfDay(value);
            if (_advanceNotificationTime == clamped) return;
            _advanceNotificationTime = clamped;
            SaveSettings();
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public GeoLocation GeoLocation => _geoLocation;

    public string? TagMigrationMessage { get; set; }

    public void SaveSettings() => PersistSettings();

    public void SetGeoLocation(GeoLocation location)
    {
        _geoLocation = location ?? new GeoLocation();
        PersistSettings();
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task<string> ExportDataAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var noteRepository = scope.ServiceProvider.GetRequiredService<INoteRepository>();
        var eventRepository = scope.ServiceProvider.GetRequiredService<ICalendarEventRepository>();
        var todoRepository = scope.ServiceProvider.GetRequiredService<ITodoRepository>();
        var tagRepository = scope.ServiceProvider.GetRequiredService<ITagRepository>();
        var tagCategoryRepository = scope.ServiceProvider.GetRequiredService<ITagCategoryRepository>();

        var exportData = new AppDataExport
        {
            ExportDate = DateTime.UtcNow
        };

        var (notes, _) =
            await noteRepository.GetPagedByOffsetAsync(0, 10000, cancellationToken: cancellationToken);
        exportData.Notes = notes.Select(NoteData.FromEntity).ToList();

        var events = await eventRepository.GetEventsInRangeAsync(
            new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2100, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            cancellationToken: cancellationToken);
        exportData.Events = events.Select(EventData.FromEntity).ToList();

        var todos = await todoRepository.GetAllAsync(cancellationToken);
        exportData.Todos = todos.Select(TodoData.FromEntity).ToList();

        var tags = await tagRepository.GetAllAsync(cancellationToken);
        exportData.Tags = tags.Select(TagData.FromEntity).ToList();

        var categories = await tagCategoryRepository.GetAllAsync(cancellationToken);
        exportData.TagCategories = categories.Select(TagCategoryData.FromEntity).ToList();

        return JsonSerializer.Serialize(exportData, JsonOpts);
    }

    public async Task<string> ExportSettingsAsync(CancellationToken cancellationToken = default)
    {
        var tagOrder = _tagColorService.GetTagOrder();

        using var scope = _scopeFactory.CreateScope();
        var tagCategoryRepository = scope.ServiceProvider.GetRequiredService<ITagCategoryRepository>();
        var categories = await tagCategoryRepository.GetAllAsync(cancellationToken);

        var exportData = new AppSettingsExport
        {
            ExportDate = DateTime.UtcNow,
            Settings = ToAppSettingsData(),
            TagColors = new TagColorsData
            {
                TagOrder = tagOrder,
                TagColors = new Dictionary<string, string>()
            },
            TagCategories = categories.Select(TagCategoryData.FromEntity).ToList()
        };

        foreach (var tag in exportData.TagColors.TagOrder)
            exportData.TagColors.TagColors[tag] = _tagColorService.GetHexForTag(tag);

        return JsonSerializer.Serialize(exportData, JsonOpts);
    }

    public string ExportSettings() => ExportSettingsAsync().GetAwaiter().GetResult();

    public async Task<string> ImportDataAsync(string json, CancellationToken cancellationToken = default)
    {
        try
        {
            var exportData = JsonSerializer.Deserialize<AppDataExport>(json, JsonOpts);
            if (exportData == null)
                return AppLabels.SettingsImportInvalidJson;

            var importedCount = 0;
            var skippedCount = 0;

            using var scope = _scopeFactory.CreateScope();
            var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var noteRepository = new NoteRepository(dbContextFactory);
                var eventRepository = new CalendarEventRepository(dbContextFactory);
                var todoRepository = new TodoRepository(dbContextFactory);
                var tagRepository = new TagRepository(dbContextFactory);
                var tagCategoryRepository = new TagCategoryRepository(dbContextFactory);

                var originalAutoDetect = db.ChangeTracker.AutoDetectChangesEnabled;
                db.ChangeTracker.AutoDetectChangesEnabled = false;

                try
                {
                    var existingNoteIds = await noteRepository.GetAllIdsAsync(cancellationToken);
                    var existingEventIds = await eventRepository.GetAllIdsAsync(cancellationToken);
                    var existingTodoIds = await todoRepository.GetAllIdsAsync(cancellationToken);
                    var existingTagIds = await tagRepository.GetAllIdsAsync(cancellationToken);
                    var existingCategoryIds = await tagCategoryRepository.GetAllIdsAsync(cancellationToken);

                    var newNotes = exportData.Notes.Where(n => !existingNoteIds.Contains(n.Id)).ToList();
                    skippedCount += exportData.Notes.Count - newNotes.Count;
                    if (newNotes.Count > 0)
                    {
                        await noteRepository.AddRangeWithIdAsync(newNotes.Select(n => n.ToEntity()), cancellationToken);
                        importedCount += newNotes.Count;
                    }

                    var newEvents = exportData.Events.Where(e => !existingEventIds.Contains(e.Id)).ToList();
                    skippedCount += exportData.Events.Count - newEvents.Count;
                    if (newEvents.Count > 0)
                    {
                        await eventRepository.AddRangeWithIdAsync(newEvents.Select(e => e.ToEntity()),
                            cancellationToken);
                        importedCount += newEvents.Count;
                    }

                    var newTodos = exportData.Todos.Where(t => !existingTodoIds.Contains(t.Id)).ToList();
                    skippedCount += exportData.Todos.Count - newTodos.Count;
                    if (newTodos.Count > 0)
                    {
                        await todoRepository.AddRangeWithIdAsync(newTodos.Select(t => t.ToEntity()), cancellationToken);
                        importedCount += newTodos.Count;
                    }

                    var newTags = exportData.Tags.Where(t => !existingTagIds.Contains(t.Id)).ToList();
                    skippedCount += exportData.Tags.Count - newTags.Count;
                    if (newTags.Count > 0)
                    {
                        foreach (var tagData in newTags)
                        {
                            var tag = tagData.ToEntity();
                            db.Tags.Add(tag);
                        }

                        importedCount += newTags.Count;
                    }

                    var newCategories = exportData.TagCategories
                        .Where(c => !existingCategoryIds.Contains(c.Id)).ToList();
                    skippedCount += exportData.TagCategories.Count - newCategories.Count;
                    if (newCategories.Count > 0)
                    {
                        foreach (var categoryData in newCategories)
                            db.TagCategories.Add(categoryData.ToEntity());

                        importedCount += newCategories.Count;
                    }

                    await db.SaveChangesAsync(cancellationToken);
                }
                finally
                {
                    db.ChangeTracker.AutoDetectChangesEnabled = originalAutoDetect;
                }

                await transaction.CommitAsync(cancellationToken);
                return string.Format(AppLabels.SettingsImportDataResult, importedCount, skippedCount);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
        catch (Exception ex)
        {
            return string.Format(AppLabels.SettingsImportDataError, ex.Message);
        }
    }

    public string ImportSettings(string json)
    {
        try
        {
            var exportData = JsonSerializer.Deserialize<AppSettingsExport>(json, JsonOpts);
            if (exportData == null)
                return AppLabels.SettingsImportInvalidJson;

            var importedCount = 0;

            if (exportData.Settings != null)
            {
                _soundEnabled = exportData.Settings.SoundEnabled;
                _isDevMode = exportData.Settings.IsDevMode;
                _uiLanguage = ParseUiLanguage(exportData.Settings.UiLanguage);
                ApplyUiLanguage(_uiLanguage);
                _defaultNotificationTime = ResolveNotificationTime(
                    exportData.Settings.DefaultNotificationMinutes,
                    exportData.Settings.DefaultNotificationHour);
                _advanceNotificationTime = ResolveNotificationTime(
                    exportData.Settings.AdvanceNotificationMinutes,
                    legacyHour: null,
                    defaultHours: 18);
                ApplyGeoFromSettingsData(exportData.Settings);
                importedCount++;
            }

            if (exportData.TagColors != null)
            {
                _tagColorService.SetTagOrder(exportData.TagColors.TagOrder);
                foreach (var kv in exportData.TagColors.TagColors) _tagColorService.SetHexForTag(kv.Key, kv.Value);
                importedCount += exportData.TagColors.TagOrder.Count;
            }

            if (exportData.TagCategories.Count > 0)
            {
                ImportTagCategoriesAsync(exportData.TagCategories).GetAwaiter().GetResult();
                importedCount += exportData.TagCategories.Count;
            }

            PersistSettings();
            SettingsChanged?.Invoke(this, EventArgs.Empty);
            return string.Format(AppLabels.SettingsImportSettingsResult, importedCount);
        }
        catch (Exception ex)
        {
            return string.Format(AppLabels.SettingsImportSettingsError, ex.Message);
        }
    }

    public async Task<byte[]> ExportDatabaseAsync(CancellationToken cancellationToken = default)
    {
        var dbPath = Path.Combine(_appDataPath, "app.db");
        var tempPath = Path.Combine(Path.GetTempPath(), $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
        if (!File.Exists(dbPath))
            throw new FileNotFoundException("Database file not found", dbPath);

        await using (var source = new SqliteConnection($"Data Source={dbPath}"))
        {
            await source.OpenAsync(cancellationToken);

            await using (var destination = new SqliteConnection($"Data Source={tempPath};Pooling=False"))
            {
                await destination.OpenAsync(cancellationToken);
                source.BackupDatabase(destination);
                await destination.CloseAsync();
            }

            await source.CloseAsync();
        }

        const int maxAttempts = 5;
        var attempt = 0;
        var delayMs = 100;

        while (true)
            try
            {
                var bytes = await File.ReadAllBytesAsync(tempPath, cancellationToken);

                try
                {
                    File.Delete(tempPath);
                }
                catch
                {
                    // ignored
                }

                return bytes;
            }
            catch (IOException) when (attempt < maxAttempts)
            {
                attempt++;
                await Task.Delay(delayMs, cancellationToken);
                delayMs *= 2;
            }
    }

    private async Task ImportTagCategoriesAsync(List<TagCategoryData> categories,
        CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var tagCategoryRepository = scope.ServiceProvider.GetRequiredService<ITagCategoryRepository>();

        foreach (var categoryData in categories)
        {
            var existing = await tagCategoryRepository.GetByNameAsync(categoryData.Name, cancellationToken);
            if (existing is null)
            {
                await tagCategoryRepository.CreateAsync(categoryData.ToEntity(), cancellationToken);
                continue;
            }

            existing.Color = categoryData.Color;
            await tagCategoryRepository.UpdateAsync(existing, cancellationToken);
        }
    }

    private void LoadSettings()
    {
        _soundEnabled = true;
        _isDevMode = false;
        _uiLanguage = AppUiLanguage.Polish;
        _defaultNotificationTime = TimeSpan.FromHours(6);
        _advanceNotificationTime = TimeSpan.FromHours(18);
        _geoLocation = new GeoLocation();

        try
        {
            if (!File.Exists(_settingsFilePath))
            {
                ApplyUiLanguage(_uiLanguage);
                // Force developer mode in Playwright tests
                if (Environment.GetEnvironmentVariable("PLAYWRIGHT_TEST") == "1")
                    _isDevMode = true;
                return;
            }

            var json = File.ReadAllText(_settingsFilePath);
            var stored = JsonSerializer.Deserialize<StoredAppSettings>(json, JsonOpts);
            if (stored is null)
            {
                ApplyUiLanguage(_uiLanguage);
                return;
            }

            _soundEnabled = stored.SoundEnabled;
            _isDevMode = stored.IsDevMode;
            _uiLanguage = ParseUiLanguage(stored.UiLanguage);
            _defaultNotificationTime = ResolveNotificationTime(
                stored.DefaultNotificationMinutes,
                stored.DefaultNotificationHour);
            _advanceNotificationTime = ResolveNotificationTime(
                stored.AdvanceNotificationMinutes,
                legacyHour: null,
                defaultHours: 18);
            if (stored.GeoLocation is not null)
                _geoLocation = stored.GeoLocation;

            ApplyUiLanguage(_uiLanguage);

            // Force developer mode in Playwright tests
            if (Environment.GetEnvironmentVariable("PLAYWRIGHT_TEST") == "1")
                _isDevMode = true;
        }
        catch
        {
            _soundEnabled = true;
            _isDevMode = false;
            _uiLanguage = AppUiLanguage.Polish;
            _defaultNotificationTime = TimeSpan.FromHours(6);
            _advanceNotificationTime = TimeSpan.FromHours(18);
            _geoLocation = new GeoLocation();
            ApplyUiLanguage(_uiLanguage);

            // Force developer mode in Playwright tests even on error
            if (Environment.GetEnvironmentVariable("PLAYWRIGHT_TEST") == "1")
                _isDevMode = true;
        }
    }

    private void PersistSettings()
    {
        try
        {
            Directory.CreateDirectory(_appDataPath);
            var stored = new StoredAppSettings
            {
                SoundEnabled = _soundEnabled,
                IsDevMode = _isDevMode,
                UiLanguage = FormatUiLanguage(_uiLanguage),
                DefaultNotificationMinutes = (int)_defaultNotificationTime.TotalMinutes,
                AdvanceNotificationMinutes = (int)_advanceNotificationTime.TotalMinutes,
                GeoLocation = _geoLocation
            };
            var json = JsonSerializer.Serialize(stored, JsonOpts);
            File.WriteAllText(_settingsFilePath, json);
        }
        catch
        {
            // Ignore save errors
        }
    }

    private AppSettingsData ToAppSettingsData() => new()
    {
        SoundEnabled = _soundEnabled,
        IsDevMode = _isDevMode,
        UiLanguage = FormatUiLanguage(_uiLanguage),
        DefaultNotificationMinutes = (int)_defaultNotificationTime.TotalMinutes,
        AdvanceNotificationMinutes = (int)_advanceNotificationTime.TotalMinutes,
        CityName = _geoLocation.CityName,
        Latitude = _geoLocation.Latitude,
        Longitude = _geoLocation.Longitude
    };

    private static void ApplyUiLanguage(AppUiLanguage language)
    {
        AppLabels.Language = language;
        var culture = AppLabels.Culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    private static AppUiLanguage ParseUiLanguage(string? value) =>
        string.Equals(value, "en", StringComparison.OrdinalIgnoreCase)
            ? AppUiLanguage.English
            : AppUiLanguage.Polish;

    private static string FormatUiLanguage(AppUiLanguage language) =>
        language == AppUiLanguage.English ? "en" : "pl";

    private static TimeSpan ClampTimeOfDay(TimeSpan value)
    {
        var totalMinutes = (int)Math.Clamp(Math.Floor(value.TotalMinutes), 0, 23 * 60 + 59);
        return TimeSpan.FromMinutes(totalMinutes);
    }

    private static TimeSpan ResolveNotificationTime(
        int? minutesFromMidnight,
        int? legacyHour,
        int defaultHours = 6)
    {
        if (minutesFromMidnight is int minutes)
            return ClampTimeOfDay(TimeSpan.FromMinutes(minutes));

        if (legacyHour is int hour)
            return ClampTimeOfDay(TimeSpan.FromHours(Math.Clamp(hour, 0, 23)));

        return TimeSpan.FromHours(defaultHours);
    }

    private void ApplyGeoFromSettingsData(AppSettingsData settings)
    {
        _geoLocation = new GeoLocation
        {
            CityName = string.IsNullOrWhiteSpace(settings.CityName)
                ? GeoDefaults.LocationDisplayName
                : settings.CityName.Trim(),
            Latitude = settings.Latitude ?? GeoDefaults.DefaultLatitude,
            Longitude = settings.Longitude ?? GeoDefaults.DefaultLongitude
        };
    }

    private sealed class StoredAppSettings
    {
        public bool SoundEnabled { get; set; } = true;
        public bool IsDevMode { get; set; }
        /// <summary>UI language code: "pl" or "en".</summary>
        public string? UiLanguage { get; set; }
        public int? DefaultNotificationMinutes { get; set; }
        /// <summary>Legacy whole hour (0–23) from older app versions.</summary>
        public int? DefaultNotificationHour { get; set; }
        public int? AdvanceNotificationMinutes { get; set; }
        public GeoLocation? GeoLocation { get; set; }
    }
}
