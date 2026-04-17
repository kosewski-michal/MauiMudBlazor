using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Map.Pages;

public partial class MapPage
{
    private void StartNewTrip()
    {
        _tripDraft = new MapTripViewModel
        {
            Name = AppLabels.MapNewTrip,
            Country = AppLabels.MapDefaultCountry,
            Region = AppLabels.MapDefaultRegion,
            IsCustom = true,
            Details = new MapTripDetails()
        };
        _activeTripId = null;
        _activeTrip = null;
        _addStopPlaceId = null;
    }

    private async Task CancelTripDraft()
    {
        _tripDraft = null;
        _routeMessage = null;
        _addStopPlaceId = null;
        _pendingFitToRoute = false;
        _markersNeedRefresh = true;
        if (_mapView is not null)
            await _mapView.ClearRouteAsync();
        StateHasChanged();
    }

    private async Task AddPlaceToDraftAsync(Guid placeId)
    {
        if (_tripDraft is null)
            StartNewTrip();

        if (_tripDraft is null)
            return;

        var stops = _tripDraft.Details.StopPlaceIds;
        if (stops.Contains(placeId))
            return;

        stops.Add(placeId);
        _tabIndex = 1;
        await PreviewDraftRouteAsync();
        _markersNeedRefresh = true;
        StateHasChanged();
    }

    private Guid? BasePlaceId => _placesById.Values.FirstOrDefault(p => p.IsBase)?.Id;

    private async Task RemoveDraftStopAsync(int index)
    {
        if (_tripDraft is null)
            return;
        var stops = _tripDraft.Details.StopPlaceIds;
        if (index < 0 || index >= stops.Count || stops.Count <= 1)
            return;

        stops.RemoveAt(index);
        await PreviewDraftRouteAsync();
    }

    private Task MoveDraftStopTupleAsync((int Index, int Delta) move) =>
        MoveDraftStopAsync(move.Index, move.Delta);

    private async Task MoveDraftStopAsync(int index, int delta)
    {
        if (_tripDraft is null)
            return;
        var stops = _tripDraft.Details.StopPlaceIds;
        var j = index + delta;
        if (index < 0 || j < 0 || index >= stops.Count || j >= stops.Count)
            return;
        (stops[index], stops[j]) = (stops[j], stops[index]);
        await PreviewDraftRouteAsync();
    }

    private async Task OnAddStopSelectedAsync(Guid? placeId)
    {
        _addStopPlaceId = null;
        if (placeId is Guid id)
            await AddPlaceToDraftAsync(id);
    }

    private List<MapPlaceViewModel> GetDraftAvailablePlaces()
    {
        if (_tripDraft is null)
            return [];

        var inTrip = _tripDraft.Details.StopPlaceIds.ToHashSet();
        return _places
            .Where(p => !inTrip.Contains(p.Id))
            .OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    private void SyncDraftStopSlugs()
    {
        if (_tripDraft is null)
            return;

        _tripDraft.Details.StopSlugs = MapTripStopHelper.ToStopSlugs(_tripDraft.Details.StopPlaceIds, _placesById);
        _tripDraft.Details.Stages = [];
    }

    private List<Guid> GetEditableStopIds(MapTripViewModel trip)
    {
        var slugToId = MapTripStopHelper.BuildSlugToId(_placesById.Values, BasePlaceId);
        return MapTripStopHelper.ResolveStopIds(trip, slugToId);
    }

    private async Task SaveTripDraftAsync()
    {
        if (_tripDraft is null)
            return;
        SyncDraftStopSlugs();

        MapTripViewModel? saved = null;
        if (!await TryRunAsync(async () => saved = await tripService.SaveAsync(_tripDraft), AppLabels.MapOperationFailed))
            return;

        snackbar.Add(AppLabels.MapTripSaved, Severity.Success);
        _tripDraft = null;
        _addStopPlaceId = null;
        await ReloadAsync();

        var trip = _trips.FirstOrDefault(t => t.Id == saved?.Id);
        if (trip is not null)
            await ShowTripAsync(trip);
        else if (_mapView is not null)
            await _mapView.ClearRouteAsync();
    }

    private async Task EditActiveTripAsync()
    {
        if (_activeTrip is null)
            return;

        var stopIds = GetEditableStopIds(_activeTrip);
        if (stopIds.Count == 0 && BasePlaceId is Guid baseId)
            stopIds.Add(baseId);

        _tripDraft = new MapTripViewModel
        {
            Id = _activeTrip.Id,
            Name = _activeTrip.Name,
            Country = _activeTrip.Country,
            Region = _activeTrip.Region,
            IsCustom = _activeTrip.IsCustom,
            ExternalSlug = _activeTrip.ExternalSlug,
            Details = new MapTripDetails
            {
                Description = _activeTrip.Details.Description,
                StopPlaceIds = stopIds,
                StopSlugs = [.. _activeTrip.Details.StopSlugs],
                TotalKm = _activeTrip.Details.TotalKm,
                DriveMinutes = _activeTrip.Details.DriveMinutes,
                DayDurationDescription = _activeTrip.Details.DayDurationDescription,
                RoadQuality = _activeTrip.Details.RoadQuality,
                RoadQualityDescription = _activeTrip.Details.RoadQualityDescription,
                Fees = _activeTrip.Details.Fees,
                FeesDescription = _activeTrip.Details.FeesDescription,
                Tips = _activeTrip.Details.Tips,
                Stages = [.. _activeTrip.Details.Stages],
                RoutePolyline = [.. _activeTrip.Details.RoutePolyline],
                RoutePolylineImported = _activeTrip.Details.RoutePolylineImported,
                ItakaComparisonJson = _activeTrip.Details.ItakaComparisonJson
            }
        };
        _activeTripId = null;
        _activeTrip = null;
        _tabIndex = 1;
        _markersNeedRefresh = true;
        await PreviewDraftRouteAsync();
        StateHasChanged();
    }

    private async Task DeleteActiveTripAsync()
    {
        if (_activeTrip is null)
            return;

        var confirmed = await dialogService.ShowMessageBox(
            AppLabels.MapDeleteTrip,
            AppLabels.MapDeleteTripConfirm,
            yesText: AppLabels.ActionDelete,
            cancelText: AppLabels.DialogCancel);

        if (confirmed != true)
            return;

        if (!await TryRunAsync(() => tripService.DeleteAsync(_activeTrip.Id), AppLabels.MapOperationFailed))
            return;

        _activeTripId = null;
        _activeTrip = null;
        _routeMessage = null;
        _pendingFitToRoute = false;
        if (_mapView is not null)
            await _mapView.ClearRouteAsync();
        snackbar.Add(AppLabels.MapTripDeleted, Severity.Info);
        await ReloadAsync();
    }

    private async Task ShowTripAsync(MapTripViewModel trip)
    {
        _activeTripId = trip.Id;
        _activeTrip = trip;
        _tripDraft = null;
        _tabIndex = 1;
        _markersNeedRefresh = true;

        try
        {
            var points = await tripService.ResolveStopCoordinatesAsync(
                trip,
                _placesById,
                appSettings.GeoLocation);

            if (points.Count < 2 && trip.Details.RoutePolyline.Count >= 2)
                points = trip.Details.RoutePolyline;

            await ApplyRouteAsync(points, updateDraftStats: false);
        }
        catch (Exception ex)
        {
            snackbar.Add(string.IsNullOrWhiteSpace(ex.Message) ? AppLabels.MapOperationFailed : ex.Message, Severity.Error);
        }
    }

    private async Task ShowPreviousTripAsync()
    {
        var index = GetActiveTripIndex();
        if (index <= 0)
            return;
        await ShowTripAsync(_trips[index - 1]);
    }

    private async Task ShowNextTripAsync()
    {
        var index = GetActiveTripIndex();
        if (index < 0 || index >= _trips.Count - 1)
            return;
        await ShowTripAsync(_trips[index + 1]);
    }

    private int GetActiveTripIndex() =>
        _activeTripId is null ? -1 : _trips.FindIndex(t => t.Id == _activeTripId);

    private async Task ClearActiveRouteAsync()
    {
        _activeTripId = null;
        _activeTrip = null;
        _routeMessage = null;
        _pendingFitToRoute = false;
        if (_mapView is not null)
            await _mapView.ClearRouteAsync();
        _markersNeedRefresh = true;
        StateHasChanged();
    }

    private async Task FocusTripStopAsync(Guid stopId)
    {
        if (_placesById.TryGetValue(stopId, out var place))
            await SelectPlaceAsync(place);
    }

    private async Task FocusTripStageAsync(string? slug)
    {
        var place = MapTripStopHelper.FindPlaceBySlug(slug, _placesById);
        if (place is not null)
            await SelectPlaceAsync(place);
    }

    private async Task PreviewDraftRouteAsync()
    {
        if (_tripDraft is null || _mapView is null)
            return;

        var points = await tripService.ResolveStopCoordinatesAsync(
            _tripDraft,
            _placesById,
            appSettings.GeoLocation);

        await ApplyRouteAsync(points, updateDraftStats: true);
    }

    private async Task ApplyRouteAsync(IReadOnlyList<MapGeoPoint> points, bool updateDraftStats)
    {
        if (points.Count < 2)
        {
            _pendingFitToRoute = false;
            _markersNeedRefresh = true;
            if (_mapView is not null)
                await _mapView.ClearRouteAsync();
            StateHasChanged();
            return;
        }

        _routeLoading = true;
        StateHasChanged();
        var route = await routingService.GetDrivingRouteAsync(points);
        _routeLoading = false;
        _routeMessage = route.UsedFallback
            ? AppLabels.MapTripRouteFallback
            : string.Format(AppLabels.MapTripRouteOsrm,
                Math.Round(route.DistanceMeters / 1000, 1),
                Math.Round(route.DurationSeconds / 60));

        if (updateDraftStats && _tripDraft is not null)
        {
            _tripDraft.Details.TotalKm = Math.Round(route.DistanceMeters / 1000, 1);
            _tripDraft.Details.DriveMinutes = (int)Math.Round(route.DurationSeconds / 60);
            _tripDraft.Details.RoutePolyline = route.Polyline;
            _tripDraft.Details.RoutePolylineImported = false;
            _tripDraft.Details.LastOsrmDistanceM = route.DistanceMeters;
            _tripDraft.Details.LastOsrmDurationSec = route.DurationSeconds;
        }

        _markersNeedRefresh = true;
        if (_mapView is not null)
            await _mapView.DrawRouteAsync(route.Polyline, route.UsedFallback);
        _pendingFitToRoute = true;
        StateHasChanged();
    }

    private string ResolveStopName(Guid stopId) =>
        MapTripStopHelper.ResolveStopName(stopId, _placesById);

    private string ResolveStageName(string? slug) =>
        MapTripStopHelper.ResolveStageName(slug, _placesById, AppLabels.MapBaseFallback);
}
