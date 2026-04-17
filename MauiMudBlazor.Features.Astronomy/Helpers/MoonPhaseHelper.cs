using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Astronomy.Helpers;

public static class MoonPhaseHelper
{
    public static string GetPhaseName(double phase)
    {
        var normalized = ((phase % 1) + 1) % 1;

        return normalized switch
        {
            < 0.03 or > 0.97 => AppLabels.MoonPhaseNew,
            < 0.22 => AppLabels.MoonPhaseWaxingCrescent,
            < 0.28 => AppLabels.MoonPhaseFirstQuarter,
            < 0.47 => AppLabels.MoonPhaseWaxingGibbous,
            < 0.53 => AppLabels.MoonPhaseFull,
            < 0.72 => AppLabels.MoonPhaseWaningGibbous,
            < 0.78 => AppLabels.MoonPhaseThirdQuarter,
            _ => AppLabels.MoonPhaseWaningCrescent
        };
    }

    public static string GetPhaseIcon(double phase)
    {
        var normalized = ((phase % 1) + 1) % 1;

        return normalized switch
        {
            < 0.03 or > 0.97 => Icons.Material.Filled.DarkMode,
            < 0.22 => Icons.Material.Filled.Brightness5,
            < 0.28 => Icons.Material.Filled.Brightness4,
            < 0.47 => Icons.Material.Filled.Brightness6,
            < 0.53 => Icons.Material.Filled.Brightness7,
            < 0.72 => Icons.Material.Filled.Brightness6,
            < 0.78 => Icons.Material.Filled.Brightness2,
            _ => Icons.Material.Filled.Brightness3
        };
    }
}
