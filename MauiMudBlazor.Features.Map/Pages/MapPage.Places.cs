using MauiMudBlazor.Features.Map.Dialogs;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Map.Pages;

public partial class MapPage
{
    private async Task OnFilterChanged(string? value)
    {
        _filter.SearchText = value;
        await ReloadAsync();
    }

    private async Task OnCountryChanged(string? value)
    {
        _filter.Country = value;
        _filter.Region = null;
        await ReloadAsync();
    }

    private async Task OnRegionChanged(string? value)
    {
        _filter.Region = value;
        await ReloadAsync();
    }

    private async Task OnFilterTagsChangedAsync(List<string> tagIds)
    {
        _filterTagIds = tagIds;
        MapFilterTagHelper.ApplyToFilter(tagIds, _filter);
        await ReloadAsync();
    }

    private int GetActiveFilterCount()
    {
        var count = MapFilterTagHelper.GetDefaultSelectedTags().Count - _filterTagIds.Count;
        if (_filter.Country is not null)
            count++;
        if (_filter.Region is not null)
            count++;
        return count;
    }

    private Task SelectPlaceAsync(MapPlaceViewModel place)
    {
        _selectedPlaceId = place.Id;
        _selectedPlace = place;
        _noteText = place.Details.UserNote ?? string.Empty;
        _noteStarred = place.Details.IsStarred;
        _pendingFocusPlaceId = place.Id;
        _markersNeedRefresh = true;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private Task ClearSelectedPlaceAsync()
    {
        _selectedPlace = null;
        _selectedPlaceId = null;
        _pendingFocusPlaceId = null;
        _markersNeedRefresh = true;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private async Task OnMarkerClickedAsync(Guid placeId)
    {
        if (_placesById.TryGetValue(placeId, out var place))
            await SelectPlaceAsync(place);
    }

    private async Task OnMarkerDetailsClickedAsync(Guid placeId)
    {
        if (_placesById.TryGetValue(placeId, out var place))
            await ShowPlaceDetailsAsync(place);
    }

    private async Task OnMapClickedAsync(MapGeoPoint point)
    {
        _pickedLat = point.Lat;
        _pickedLon = point.Lon;
        if (_mapView is not null)
            await _mapView.SetPickPointAsync(point.Lat, point.Lon);
        StateHasChanged();
    }

    private async Task AddPlaceAsync()
    {
        var geo = appSettings.GeoLocation;
        var parameters = new DialogParameters<MapPlaceDialog>
        {
            { x => x.Place, null },
            { x => x.InitialLatitude, _pickedLat },
            { x => x.InitialLongitude, _pickedLon }
        };
        var dialog = await dialogService.ShowAsync<MapPlaceDialog>(AppLabels.MapAddPlace, parameters);
        var result = await dialog.Result;
        if (result is null || result.Canceled || result.Data is not MapPlaceViewModel model)
            return;

        if (string.IsNullOrWhiteSpace(model.Country))
            model.Country = AppLabels.MapDefaultCountry;
        if (string.IsNullOrWhiteSpace(model.Region))
            model.Region = AppLabels.MapDefaultRegion;
        if (model.Latitude == 0 && model.Longitude == 0 && geo is not null)
        {
            model.Latitude = geo.Latitude;
            model.Longitude = geo.Longitude;
        }

        if (!await TryRunAsync(() => placeService.SaveAsync(model), AppLabels.MapOperationFailed))
            return;

        snackbar.Add(AppLabels.MapPlaceSaved, Severity.Success);
        _pickedLat = null;
        _pickedLon = null;
        if (_mapView is not null)
            await _mapView.ClearPickPointAsync();
        await ReloadAsync();
    }

    private async Task ShowPlaceDetailsAsync(MapPlaceViewModel place)
    {
        await SelectPlaceAsync(place);

        var parameters = new DialogParameters<MapPlaceDetailsDialog> { { x => x.Place, place } };
        var dialog = await dialogService.ShowAsync<MapPlaceDetailsDialog>(AppLabels.MapPlaceDetails, parameters, FullScreenDialog);
        var result = await dialog.Result;
        if (result is null || result.Canceled)
            return;

        if (result.Data is MapPlaceDetailsDialogResult.Deleted)
        {
            if (_selectedPlaceId == place.Id)
            {
                _selectedPlace = null;
                _selectedPlaceId = null;
            }
            snackbar.Add(AppLabels.MapPlaceDeleted, Severity.Info);
            await ReloadAsync();
            return;
        }

        if (result.Data is MapPlaceDetailsDialogResult.Edit)
            await EditPlaceAsync(place);
    }

    private async Task EditPlaceAsync(MapPlaceViewModel place)
    {
        var parameters = new DialogParameters<MapPlaceDialog> { { x => x.Place, place } };
        var dialog = await dialogService.ShowAsync<MapPlaceDialog>(AppLabels.MapEditPlace, parameters, FullScreenPlaceEditorDialog);
        var result = await dialog.Result;
        if (result is null || result.Canceled || result.Data is not MapPlaceViewModel model)
            return;

        if (!await TryRunAsync(() => placeService.SaveAsync(model), AppLabels.MapOperationFailed))
            return;

        snackbar.Add(AppLabels.MapPlaceSaved, Severity.Success);
        await ReloadAsync();
    }

    private async Task EditSelectedPlaceAsync()
    {
        if (_selectedPlace is null)
            return;
        await EditPlaceAsync(_selectedPlace);
    }

    private async Task DeleteSelectedPlaceAsync()
    {
        if (_selectedPlace is null)
            return;

        var confirmed = await dialogService.ShowMessageBox(
            AppLabels.MapDeletePlace,
            AppLabels.MapDeletePlaceConfirm,
            yesText: AppLabels.ActionDelete,
            cancelText: AppLabels.DialogCancel);

        if (confirmed != true)
            return;

        if (!await TryRunAsync(() => placeService.DeleteAsync(_selectedPlace.Id), AppLabels.MapOperationFailed))
            return;

        _selectedPlace = null;
        _selectedPlaceId = null;
        snackbar.Add(AppLabels.MapPlaceDeleted, Severity.Info);
        await ReloadAsync();
    }

    private async Task SetSelectedAsBaseAsync()
    {
        if (_selectedPlace is null)
            return;
        if (!await TryRunAsync(() => placeService.SetAsBaseAsync(_selectedPlace.Id), AppLabels.MapOperationFailed))
            return;
        snackbar.Add(AppLabels.MapBaseSet, Severity.Success);
        await ReloadAsync();
    }

    private async Task SaveNoteAsync()
    {
        if (_selectedPlace is null)
            return;
        if (!await TryRunAsync(() => placeService.UpdateNoteAsync(_selectedPlace.Id, _noteText, _noteStarred), AppLabels.MapOperationFailed))
            return;
        snackbar.Add(AppLabels.MapPlaceSaved, Severity.Success);
        await ReloadAsync();
    }
}
