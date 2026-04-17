using MauiMudBlazor.Features.Dashboard.Components;
using MauiMudBlazor.Features.Dashboard.Models;
using MauiMudBlazor.Features.Dashboard.Services;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Dashboard.Pages;

public partial class DashboardPage : ComponentBase
{
    [Inject] private DashboardDataService DataService { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;

    private DashboardViewModel? _viewModel;
    private bool _loading = true;
    private DashboardCelebrationOverlay? _celebrationOverlay;
    private bool _celebrationPlayed;

    protected override async Task OnInitializedAsync()
    {
        await ReloadAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_loading || _viewModel is null || _celebrationPlayed || _celebrationOverlay is null)
            return;

        _celebrationPlayed = true;
        await _celebrationOverlay.PlayAsync(_viewModel.AccomplishmentScore);
    }

    private async Task ReloadAsync()
    {
        _loading = true;
        _celebrationPlayed = false;
        StateHasChanged();

        try
        {
            _viewModel = await DataService.LoadAsync();
        }
        finally
        {
            _loading = false;
            StateHasChanged();
        }
    }

    private void NavigateTo(string url) => Navigation.NavigateTo(url);
}
