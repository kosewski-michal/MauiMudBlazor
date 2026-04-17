using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Models;

namespace MauiMudBlazor.Shared.Services.Interfaces;

public interface IAppSettingsService
{
    event EventHandler? SettingsChanged;

    bool SoundEnabled { get; set; }
    bool IsDevMode { get; set; }
    /// <summary>UI language (Polish by default). Updates <see cref="AppLabels.Language"/>.</summary>
    AppUiLanguage UiLanguage { get; set; }
    /// <summary>Default reminder time of day (local), e.g. 06:37 — used for offsets 0–2 days.</summary>
    TimeSpan DefaultNotificationTime { get; set; }
    /// <summary>Reminder time for suggestions 3+ days before the event (local), default 18:00.</summary>
    TimeSpan AdvanceNotificationTime { get; set; }
    GeoLocation GeoLocation { get; }
    string? TagMigrationMessage { get; set; }

    void SaveSettings();
    void SetGeoLocation(GeoLocation location);
    Task<string> ExportDataAsync(CancellationToken cancellationToken = default);
    string ExportSettings();
    Task<string> ImportDataAsync(string json, CancellationToken cancellationToken = default);
    string ImportSettings(string json);
    Task<byte[]> ExportDatabaseAsync(CancellationToken cancellationToken = default);
}
