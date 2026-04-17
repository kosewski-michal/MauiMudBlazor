using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Map.Dialogs;

public partial class MapPlaceDialog
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    [Parameter] public MapPlaceViewModel? Place { get; set; }

    [Parameter] public double? InitialLatitude { get; set; }

    [Parameter] public double? InitialLongitude { get; set; }

    [Inject] private ISnackbar Snackbar { get; set; } = null!;

    private MapPlaceViewModel _model = new();
    private double? _rating;
    private IEnumerable<string> _optionalTagSlugs = [];
    private string _photoUrlsText = string.Empty;
    private bool _busAvailable;
    private int _busTransfers;
    private int? _busTime;
    private string? _busDesc;
    private bool _hikePossible;
    private bool _hikeBusAndHike;
    private string? _hikeTime;
    private string? _hikeDifficulty;
    private string? _hikeDesc;
    private List<string> _placeTypeTags = [];
    private bool IsEdit => Place is not null;
    private bool _hydrated;

    protected override void OnParametersSet()
    {
        if (_hydrated)
            return;

        if (Place is not null)
        {
            HydrateFromPlace(Place);
            _hydrated = true;
            return;
        }

        if (InitialLatitude is not null && InitialLongitude is not null)
        {
            _model.Latitude = InitialLatitude.Value;
            _model.Longitude = InitialLongitude.Value;
            HydrateAuxiliaryFields();
            _hydrated = true;
        }
    }

    private void HydrateFromPlace(MapPlaceViewModel place)
    {
        _model = new MapPlaceViewModel
        {
            Id = place.Id,
            Name = place.Name,
            Latitude = place.Latitude,
            Longitude = place.Longitude,
            Country = place.Country,
            Region = place.Region,
            PlaceType = place.PlaceType,
            Rating = place.Rating,
            Tags = place.Tags.ToList(),
            ExternalSlug = place.ExternalSlug,
            IsBase = place.IsBase,
            Details = place.Details
        };
        HydrateAuxiliaryFields();
    }

    private void HydrateAuxiliaryFields()
    {
        _rating = _model.Rating;
        _optionalTagSlugs = MapPlaceTagHelper.GetOptionalTagSlugs(_model.Tags);
        _photoUrlsText = string.Join(Environment.NewLine, _model.Details.PhotoUrls);
        _busAvailable = _model.Details.Bus?.Available == true;
        _busTransfers = _model.Details.Bus?.Transfers ?? 0;
        _busTime = _model.Details.Bus?.TimeMinutes;
        _busDesc = _model.Details.Bus?.Description;
        _hikePossible = _model.Details.Hike?.Possible == true;
        _hikeBusAndHike = _model.Details.Hike?.BusAndHike == true;
        _hikeTime = _model.Details.Hike?.TimeDescription;
        _hikeDifficulty = _model.Details.Hike?.Difficulty;
        _hikeDesc = _model.Details.Hike?.Description;
        _placeTypeTags = string.IsNullOrWhiteSpace(_model.PlaceType)
            ? []
            : [MapPlaceTypeHelper.NormalizeStoredPlaceType(_model.PlaceType)];
    }

    private Task OnPlaceTypeTagsChanged(List<string> tags)
    {
        _placeTypeTags = tags;
        _model.PlaceType = tags.FirstOrDefault() ?? string.Empty;
        return Task.CompletedTask;
    }

    private static string GetOptionalTagsSummary(List<string> selected) =>
        selected.Count == 0
            ? string.Empty
            : string.Join(", ", selected.Select(MapPlaceTagHelper.GetDisplayLabel));

    private void Cancel() => MudDialog.Cancel();

    private void Submit()
    {
        if (string.IsNullOrWhiteSpace(_model.Name))
        {
            Snackbar.Add(AppLabels.MapFieldNameRequired, Severity.Warning);
            return;
        }

        _model.PlaceType = _placeTypeTags.FirstOrDefault() ?? string.Empty;
        _model.Rating = _rating;
        var selected = MapPlaceTagHelper.ApplyOptionalTagSlugs(_optionalTagSlugs);
        _busAvailable = selected.Contains(MapPlaceTagHelper.BusTag, StringComparer.OrdinalIgnoreCase);
        _hikePossible = selected.Contains(MapPlaceTagHelper.HikeTag, StringComparer.OrdinalIgnoreCase);
        _hikeBusAndHike = selected.Contains(MapPlaceTagHelper.BusHikeTag, StringComparer.OrdinalIgnoreCase);
        _model.Tags = selected;
        _model.Details.PhotoUrls = _photoUrlsText
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        _model.Details.Bus = _busAvailable || _busTransfers > 0 || _busTime.HasValue || !string.IsNullOrWhiteSpace(_busDesc)
            ? new MapPlaceBusInfo
            {
                Available = _busAvailable,
                Transfers = _busTransfers,
                TimeMinutes = _busTime,
                Description = _busDesc
            }
            : null;

        _model.Details.Hike = _hikePossible || _hikeBusAndHike || !string.IsNullOrWhiteSpace(_hikeTime) ||
                              !string.IsNullOrWhiteSpace(_hikeDifficulty) || !string.IsNullOrWhiteSpace(_hikeDesc)
            ? new MapPlaceHikeInfo
            {
                Possible = _hikePossible,
                BusAndHike = _hikeBusAndHike,
                TimeDescription = _hikeTime,
                Difficulty = _hikeDifficulty,
                Description = _hikeDesc
            }
            : null;

        MudDialog.Close(DialogResult.Ok(_model));
    }
}
