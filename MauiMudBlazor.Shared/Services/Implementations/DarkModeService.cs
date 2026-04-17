namespace MauiMudBlazor.Shared.Services.Implementations;

public class DarkModeService
{
    public bool IsDarkMode { get; private set; }

    public void SetDarkMode(bool isDarkMode)
    {
        IsDarkMode = isDarkMode;
        DarkModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? DarkModeChanged;
}
