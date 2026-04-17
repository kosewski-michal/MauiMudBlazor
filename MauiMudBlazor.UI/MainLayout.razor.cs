using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MudBlazor;

namespace MauiMudBlazor.Shared.Layout;

public partial class MainLayout : LayoutComponentBase, IDisposable
{
    private readonly MudTheme _theme = new();
    private bool _drawerOpen = true;
    private MudThemeProvider? _mudThemeProvider;
    private string? _devScreenName;

    [Inject] private DarkModeService DarkModeService { get; set; } = null!;
    [Inject] private IJSRuntime JsRuntime { get; set; } = null!;
    [Inject] private IAppSettingsService AppSettingsService { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private NavCenterTextService NavCenterTextService { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private IQuickSearchDialogService QuickSearchDialogService { get; set; } = null!;

    private static bool ShouldSuppressSnackbars =>
        string.Equals(
            Environment.GetEnvironmentVariable("PLAYWRIGHT_SUPPRESS_SNACKBARS"),
            "1",
            StringComparison.Ordinal);

    public bool IsDarkMode
    {
        get => DarkModeService.IsDarkMode;
        set => DarkModeService.SetDarkMode(value);
    }

    public string DarkLightModeButtonIcon => IsDarkMode switch
    {
        true => Icons.Material.Rounded.LightMode,
        false => Icons.Material.Outlined.DarkMode
    };

    private void DrawerToggle() => _drawerOpen = !_drawerOpen;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || _mudThemeProvider is null)
            return;

        var systemDarkMode = await _mudThemeProvider.GetSystemDarkModeAsync();
        DarkModeService.SetDarkMode(systemDarkMode);

        if (AppSettingsService.TagMigrationMessage is not null)
        {
            Snackbar.Add(AppSettingsService.TagMigrationMessage, Severity.Success,
                config => config.VisibleStateDuration = 5000);
            AppSettingsService.TagMigrationMessage = null;
        }

        StateHasChanged();
    }

    protected override void OnInitialized()
    {
        DarkModeService.DarkModeChanged += OnDarkModeChanged;
        NavCenterTextService.OnChanged += OnCenterTextChanged;
        AppSettingsService.SettingsChanged += OnSettingsChanged;
        NavigationManager.LocationChanged += OnLocationChanged;
        RefreshDevScreenName();
    }

    private void OnDarkModeChanged(object? sender, EventArgs e) => StateHasChanged();

    private void OnCenterTextChanged() => StateHasChanged();

    private void OnSettingsChanged(object? sender, EventArgs e) => InvokeAsync(StateHasChanged);

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        RefreshDevScreenName();
        InvokeAsync(StateHasChanged);
    }

    private void RefreshDevScreenName()
    {
        var relative = NavigationManager.ToBaseRelativePath(NavigationManager.Uri);
        if (string.IsNullOrEmpty(relative))
            relative = "/";
        else if (!relative.StartsWith('/'))
            relative = "/" + relative;

        _devScreenName = DevScreenNames.Resolve(relative);
    }

    private void DarkModeToggle() => DarkModeService.SetDarkMode(!IsDarkMode);

    private async Task OpenQuickSearchAsync() => await QuickSearchDialogService.OpenAsync();

    private async Task OnWindowKeyDownAsync(KeyboardEventArgs e)
    {
        if (!(e.CtrlKey || e.MetaKey) || e.AltKey || !string.Equals(e.Key, "k", StringComparison.OrdinalIgnoreCase))
            return;

        await OpenQuickSearchAsync();
    }

    private async Task CloseDrawer()
    {
        var shouldClose = await JsRuntime.InvokeAsync<bool>(
            "eval", "window.matchMedia('(max-width: 767.98px)').matches");

        if (!shouldClose)
            return;

        _drawerOpen = false;
        StateHasChanged();
    }

    public void Dispose()
    {
        DarkModeService.DarkModeChanged -= OnDarkModeChanged;
        NavCenterTextService.OnChanged -= OnCenterTextChanged;
        AppSettingsService.SettingsChanged -= OnSettingsChanged;
        NavigationManager.LocationChanged -= OnLocationChanged;
    }
}
