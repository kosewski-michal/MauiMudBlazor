using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Models;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace MauiMudBlazor.Features.Settings.Pages;

public partial class SettingsPage
{
    [Inject] private IAppSettingsService AppSettings { get; set; } = null!;
    [Inject] private IAppPlatformCapabilities PlatformCapabilities { get; set; } = null!;
    [Inject] private IFileDownloadService FileDownload { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;
    [Inject] private IMapPlaceService PlaceService { get; set; } = null!;
    [Inject] private IMapTripService TripService { get; set; } = null!;
    [Inject] private IAppVersionInfo AppVersionInfo { get; set; } = null!;
    [Inject] private NotificationTestService NotificationTestService { get; set; } = null!;
    [Inject] private ILogger<SettingsPage> Logger { get; set; } = null!;

    private bool _soundEnabled;
    private bool _isDevMode;
    private AppUiLanguage _uiLanguage = AppUiLanguage.Polish;
    private TimeSpan? _defaultNotificationTime;
    private TimeSpan? _advanceNotificationTime;
    private string _appVersion = string.Empty;
    private string _importMessage = string.Empty;
    private Severity _importSeverity = Severity.Info;
    private string _exportMessage = string.Empty;
    private Severity _exportSeverity = Severity.Success;

    private PolandCityEntry? _selectedCity;
    private string _cityName = GeoDefaults.LocationDisplayName;
    private double _latitude = GeoDefaults.DefaultLatitude;
    private double _longitude = GeoDefaults.DefaultLongitude;
    private string _locationMessage = string.Empty;
    private Severity _locationSeverity = Severity.Info;
    private bool _mapClearBusy;
    private string _mapClearMessage = string.Empty;
    private Severity _mapClearSeverity = Severity.Info;

    private bool _testNotificationBusy;
    private string _testNotificationMessage = string.Empty;
    private Severity _testNotificationSeverity = Severity.Info;

    protected override void OnInitialized()
    {
        _soundEnabled = AppSettings.SoundEnabled;
        _isDevMode = AppSettings.IsDevMode;
        _uiLanguage = AppSettings.UiLanguage;
        _defaultNotificationTime = AppSettings.DefaultNotificationTime;
        _advanceNotificationTime = AppSettings.AdvanceNotificationTime;
        _appVersion = AppVersionInfo.DisplayText;
        LoadLocationFromSettings();
    }

    private void LoadLocationFromSettings()
    {
        var geo = AppSettings.GeoLocation;
        _cityName = geo.CityName;
        _latitude = geo.Latitude;
        _longitude = geo.Longitude;
        _selectedCity = PolandGpsCatalog.FindByCityName(geo.CityName);
    }

    private void OnSoundEnabledChanged() => AppSettings.SoundEnabled = _soundEnabled;

    private void OnIsDevModeChanged() => AppSettings.IsDevMode = _isDevMode;

    private void OnUiLanguageChanged() => AppSettings.UiLanguage = _uiLanguage;

    private void OnDefaultNotificationTimeChanged()
    {
        if (_defaultNotificationTime is { } time)
            AppSettings.DefaultNotificationTime = time;
        else
            _defaultNotificationTime = AppSettings.DefaultNotificationTime;
    }

    private void OnAdvanceNotificationTimeChanged()
    {
        if (_advanceNotificationTime is { } time)
            AppSettings.AdvanceNotificationTime = time;
        else
            _advanceNotificationTime = AppSettings.AdvanceNotificationTime;
    }

    private Task OnCitySelected(PolandCityEntry? city)
    {
        _selectedCity = city;
        if (city is not null)
        {
            _cityName = city.City;
            _latitude = city.Latitude;
            _longitude = city.Longitude;
        }

        return Task.CompletedTask;
    }

    private void SaveLocation()
    {
        if (!TryValidateLocation(out var error))
        {
            _locationMessage = error;
            _locationSeverity = Severity.Error;
            StateHasChanged();
            return;
        }

        AppSettings.SetGeoLocation(new GeoLocation
        {
            CityName = _cityName.Trim(),
            Latitude = _latitude,
            Longitude = _longitude
        });

        _locationMessage = AppLabels.SettingsLocationSaved;
        _locationSeverity = Severity.Success;
        StateHasChanged();
    }

    private bool TryValidateLocation(out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(_cityName))
        {
            error = AppLabels.SettingsLocationInvalid;
            return false;
        }

        if (_latitude < -90 || _latitude > 90 || _longitude < -180 || _longitude > 180)
        {
            error = AppLabels.SettingsLocationInvalid;
            return false;
        }

        return true;
    }

    private static string CityToString(PolandCityEntry? city) => city?.City ?? string.Empty;

    private async Task ExportData()
    {
        try
        {
            var json = await AppSettings.ExportDataAsync(CancellationToken.None);
            var fileName = $"dane_{DateTime.Now:yyyyMMdd_HHmmss}.json";

            await FileDownload.DownloadTextFileAsync(fileName, json);
            _exportMessage = string.Format(AppLabels.SettingsDownloadedFile, fileName);
            _exportSeverity = Severity.Success;
        }
        catch (Exception ex)
        {
            _exportMessage = string.Format(AppLabels.SettingsExportError, ex.Message);
            _exportSeverity = Severity.Error;
            await Console.Error.WriteLineAsync($"Export data error: {ex.Message}");
        }

        StateHasChanged();
    }

    private async Task ImportData(InputFileChangeEventArgs e)
    {
        try
        {
            var file = e.File;

            using var reader = new StreamReader(file.OpenReadStream());
            var json = await reader.ReadToEndAsync();

            _importMessage = await AppSettings.ImportDataAsync(json, CancellationToken.None);
            _importSeverity = Severity.Success;
        }
        catch (Exception ex)
        {
            _importMessage = string.Format(AppLabels.SettingsImportError, ex.Message);
            _importSeverity = Severity.Error;
        }

        StateHasChanged();
    }

    private async Task ExportSettings()
    {
        try
        {
            var json = AppSettings.ExportSettings();
            var fileName = $"ustawienia_{DateTime.Now:yyyyMMdd_HHmmss}.json";

            await FileDownload.DownloadTextFileAsync(fileName, json);
            _exportMessage = string.Format(AppLabels.SettingsDownloadedFile, fileName);
            _exportSeverity = Severity.Success;
        }
        catch (Exception ex)
        {
            _exportMessage = string.Format(AppLabels.SettingsExportError, ex.Message);
            _exportSeverity = Severity.Error;
            await Console.Error.WriteLineAsync($"Export settings error: {ex.Message}");
        }

        StateHasChanged();
    }

    private async Task ImportSettings(InputFileChangeEventArgs e)
    {
        try
        {
            var file = e.File;

            using var reader = new StreamReader(file.OpenReadStream());
            var json = await reader.ReadToEndAsync();

            _importMessage = AppSettings.ImportSettings(json);
            _importSeverity = Severity.Success;
            _soundEnabled = AppSettings.SoundEnabled;
            _isDevMode = AppSettings.IsDevMode;
            _uiLanguage = AppSettings.UiLanguage;
            _defaultNotificationTime = AppSettings.DefaultNotificationTime;
            _advanceNotificationTime = AppSettings.AdvanceNotificationTime;
            LoadLocationFromSettings();
        }
        catch (Exception ex)
        {
            _importMessage = string.Format(AppLabels.SettingsImportError, ex.Message);
            _importSeverity = Severity.Error;
        }

        StateHasChanged();
    }

    private async Task ExportDatabase()
    {
        try
        {
            var dbBytes = await AppSettings.ExportDatabaseAsync(CancellationToken.None);
            var fileName = $"baza_danych_{DateTime.Now:yyyyMMdd_HHmmss}.db";

            await FileDownload.DownloadBinaryFileAsync(fileName, dbBytes);
            _exportMessage = string.Format(AppLabels.SettingsDownloadedFile, fileName);
            _exportSeverity = Severity.Success;
        }
        catch (Exception ex)
        {
            _exportMessage = string.Format(AppLabels.SettingsExportError, ex.Message);
            _exportSeverity = Severity.Error;
            await Console.Error.WriteLineAsync($"Export database error: {ex.Message}");
        }

        StateHasChanged();
    }

    private async Task ClearMapDataAsync()
    {
        var confirmed = await DialogService.ShowMessageBox(
            AppLabels.SettingsClearMapData,
            AppLabels.SettingsClearMapDataConfirm,
            yesText: AppLabels.SettingsClearMapDataButton,
            cancelText: AppLabels.DialogCancel);

        if (confirmed != true)
            return;

        _mapClearBusy = true;
        _mapClearMessage = string.Empty;
        StateHasChanged();

        try
        {
            var tripsRemoved = await TripService.ClearAllAsync();
            var placesRemoved = await PlaceService.ClearAllAsync();
            _mapClearMessage = string.Format(AppLabels.SettingsClearMapDataSuccess, placesRemoved, tripsRemoved);
            _mapClearSeverity = Severity.Success;
        }
        catch (Exception ex)
        {
            _mapClearMessage = string.Format(AppLabels.SettingsDeleteError, ex.Message);
            _mapClearSeverity = Severity.Error;
            await Console.Error.WriteLineAsync($"Clear map data error: {ex.Message}");
        }
        finally
        {
            _mapClearBusy = false;
            StateHasChanged();
        }
    }

    private async Task SendTestNotificationAsync()
    {
        _testNotificationBusy = true;
        _testNotificationMessage = string.Empty;
        await InvokeAsync(StateHasChanged);

        try
        {
            var (success, message) = await NotificationTestService.ExecuteTestAsync();
            _testNotificationMessage = message;
            _testNotificationSeverity = success ? Severity.Success : Severity.Error;
        }
        catch (Exception ex)
        {
            _testNotificationMessage = string.Format(AppLabels.SettingsUnexpectedError, ex.Message);
            _testNotificationSeverity = Severity.Error;
            Logger.LogError(ex, "Send test notification error");
        }
        finally
        {
            _testNotificationBusy = false;
            await InvokeAsync(StateHasChanged);
        }
    }
}
