using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Map.Pages;

public partial class MapPage
{
    private Task ImportDataAsync() => ImportDataCoreAsync(overwriteExisting: false);

    private async Task ImportOverwriteDataAsync()
    {
        var confirmed = await dialogService.ShowMessageBox(
            AppLabels.MapImportOverwrite,
            AppLabels.MapImportOverwriteConfirm,
            yesText: AppLabels.MapImportOverwrite,
            cancelText: AppLabels.DialogCancel);

        if (confirmed != true)
            return;

        await ImportDataCoreAsync(overwriteExisting: true);
    }

    private async Task ImportDataCoreAsync(bool overwriteExisting)
    {
        var path = await importFileAccess.PickMiejscaJsonPathAsync();
        if (string.IsNullOrWhiteSpace(path))
            return;

        _ioBusy = true;
        StateHasChanged();

        try
        {
            var options = overwriteExisting
                ? new MapImportOptions { OverwriteExisting = true }
                : null;

            var result = await importService.ImportFromMiejscaJsonPathAsync(path, options);
            if (!result.Success)
            {
                snackbar.Add(result.ErrorMessage ?? AppLabels.MapImportFailed, Severity.Error);
                return;
            }

            if (overwriteExisting)
            {
                snackbar.Add(
                    string.Format(
                        AppLabels.MapImportOverwriteSuccess,
                        result.PlacesUpdated,
                        result.TripsUpdated,
                        result.PlacesImported,
                        result.TripsImported,
                        result.PlacesSkipped,
                        result.TripsSkipped),
                    Severity.Success);
            }
            else
            {
                snackbar.Add(
                    string.Format(AppLabels.MapImportSuccess, result.PlacesImported, result.TripsImported, result.PlacesSkipped, result.TripsSkipped),
                    Severity.Success);
            }

            await ReloadAsync();
        }
        catch (Exception ex)
        {
            snackbar.Add(string.IsNullOrWhiteSpace(ex.Message) ? AppLabels.MapImportFailed : ex.Message, Severity.Error);
        }
        finally
        {
            _ioBusy = false;
            StateHasChanged();
        }
    }

    private async Task ExportDataAsync()
    {
        var directory = await importFileAccess.PickExportDirectoryAsync();
        if (string.IsNullOrWhiteSpace(directory))
            return;

        _ioBusy = true;
        StateHasChanged();

        try
        {
            var result = await exportService.ExportToDirectoryAsync(directory);
            if (!result.Success)
            {
                snackbar.Add(result.ErrorMessage ?? AppLabels.MapExportFailed, Severity.Error);
                return;
            }

            snackbar.Add(string.Format(AppLabels.MapExportSuccess, result.PlacesExported, result.TripsExported), Severity.Success);
        }
        catch (Exception ex)
        {
            snackbar.Add(string.IsNullOrWhiteSpace(ex.Message) ? AppLabels.MapExportFailed : ex.Message, Severity.Error);
        }
        finally
        {
            _ioBusy = false;
            StateHasChanged();
        }
    }
}
