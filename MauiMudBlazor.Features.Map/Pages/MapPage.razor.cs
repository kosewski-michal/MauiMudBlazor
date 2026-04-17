using MauiMudBlazor.Features.Map.Components;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services.Interfaces;
using MudBlazor;

namespace MauiMudBlazor.Features.Map.Pages;

public partial class MapPage(
    IMapPlaceService placeService,
    IMapTripService tripService,
    IMapRoutingService routingService,
    IMapImportService importService,
    IMapExportService exportService,
    IMapImportFileAccess importFileAccess,
    IAppSettingsService appSettings,
    IDialogService dialogService,
    ISnackbar snackbar)
{
    [Microsoft.AspNetCore.Components.Inject]
    private IAppPlatformCapabilities PlatformCapabilities { get; set; } = null!;

    private MapLeafletView? _mapView;
    private int _tabIndex;
    private readonly MapPlaceFilter _filter = CreateDefaultFilter();
    private List<MapPlaceViewModel> _places = [];
    private List<MapTripViewModel> _trips = [];
    private Dictionary<Guid, MapPlaceViewModel> _placesById = new();
    private List<string> _countries = [];
    private List<string> _regions = [];
    private Guid? _selectedPlaceId;
    private MapPlaceViewModel? _selectedPlace;
    private string _noteText = string.Empty;
    private bool _noteStarred;
    private MapTripViewModel? _tripDraft;
    private MapTripViewModel? _activeTrip;
    private Guid? _activeTripId;
    private bool _routeLoading;
    private bool _pageLoading;
    private bool _ioBusy;
    private string? _routeMessage;
    private double _mapCenterLat = MapDefaults.CenterLat;
    private double _mapCenterLon = MapDefaults.CenterLon;
    private bool _markersNeedRefresh = true;
    private bool _pendingFitToRoute;
    private double? _pickedLat;
    private double? _pickedLon;
    private Guid? _pendingFocusPlaceId;
    private List<string> _filterTagIds = [];
    private Guid? _addStopPlaceId;

    private static readonly DialogOptions FullScreenDialog = new() { FullScreen = true, CloseButton = true };
    private static readonly DialogOptions FullScreenPlaceEditorDialog = new() { FullScreen = true, CloseButton = false };

    private static MapPlaceFilter CreateDefaultFilter()
    {
        var filter = new MapPlaceFilter();
        foreach (var tagId in MapFilterTagHelper.GetDefaultSelectedTags())
            filter.SelectedFilterTags.Add(tagId);
        return filter;
    }

    protected override async Task OnInitializedAsync()
    {
        _filterTagIds = MapFilterTagHelper.GetDefaultSelectedTags();
        MapFilterTagHelper.ApplyToFilter(_filterTagIds, _filter);

        var geo = appSettings.GeoLocation;
        if (geo is { Latitude: >= -90 and <= 90, Longitude: >= -180 and <= 180 })
        {
            _mapCenterLat = geo.Latitude;
            _mapCenterLon = geo.Longitude;
        }

        await ReloadAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_mapView is null || !_markersNeedRefresh)
            return;

        var focusId = _pendingFocusPlaceId ?? _selectedPlaceId;

        try
        {
            await _mapView.InvalidateSizeAsync();
            await RefreshMapMarkersAsync();
            _markersNeedRefresh = false;

            if (_pendingFitToRoute)
            {
                _pendingFitToRoute = false;
                _pendingFocusPlaceId = null;
                await _mapView.FitToRouteAsync();
                return;
            }

            _pendingFocusPlaceId = null;
            if (focusId is Guid id && _placesById.TryGetValue(id, out var focusPlace))
                await _mapView.FocusAsync(focusPlace.Id, focusPlace.Latitude, focusPlace.Longitude);
            else
                await _mapView.FitToMarkersAsync();
        }
        catch
        {
            // Map interop may fail during teardown; ignore.
        }
    }

    private async Task ReloadAsync()
    {
        _pageLoading = true;
        StateHasChanged();

        try
        {
            _countries = await placeService.GetDistinctCountriesAsync();
            _regions = await placeService.GetDistinctRegionsAsync(_filter.Country);
            _places = await placeService.GetFilteredAsync(_filter);
            _placesById = _places.ToDictionary(p => p.Id);
            _trips = await tripService.GetAllAsync();

            if (_activeTripId is not null)
                _activeTrip = _trips.FirstOrDefault(t => t.Id == _activeTripId);

            if (_selectedPlaceId is not null)
                _selectedPlace = _placesById.GetValueOrDefault(_selectedPlaceId.Value);

            _markersNeedRefresh = true;
        }
        catch (Exception ex)
        {
            snackbar.Add(string.IsNullOrWhiteSpace(ex.Message) ? AppLabels.MapOperationFailed : ex.Message, Severity.Error);
        }
        finally
        {
            _pageLoading = false;
            StateHasChanged();
        }
    }

    private async Task RefreshMapMarkersAsync()
    {
        if (_mapView is null)
            return;
        var markers = placeService.ToMarkers(_places, _selectedPlaceId);
        await _mapView.SetMarkersAsync(markers);
    }

    private async Task<bool> TryRunAsync(Func<Task> action, string fallbackMessage)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception ex)
        {
            snackbar.Add(string.IsNullOrWhiteSpace(ex.Message) ? fallbackMessage : ex.Message, Severity.Error);
            return false;
        }
    }
}
