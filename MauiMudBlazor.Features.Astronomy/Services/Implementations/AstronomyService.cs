using MauiMudBlazor.Features.Astronomy.Helpers;
using MauiMudBlazor.Features.Astronomy.Models;
using MauiMudBlazor.Features.Astronomy.Services.Interfaces;
using MauiMudBlazor.Shared.Services.Interfaces;
using SunCalcNet;
using SunCalcNet.Model;

namespace MauiMudBlazor.Features.Astronomy.Services.Implementations;

public sealed class AstronomyService(IAppSettingsService appSettings) : IAstronomyService
{
    public AstronomyDayInfo GetDayInfo(DateTime date)
    {
        var calculationDate = date.Date.AddHours(12);
        var geo = appSettings.GeoLocation;
        var lat = geo.Latitude;
        var lng = geo.Longitude;

        var sunPhases = SunCalc.GetSunPhases(calculationDate, lat, lng).ToList();
        var sunrise = sunPhases.First(p => p.Name == SunPhaseName.Sunrise).PhaseTime.ToLocalTime();
        var sunset = sunPhases.First(p => p.Name == SunPhaseName.Sunset).PhaseTime.ToLocalTime();

        var moonIllum = MoonCalc.GetMoonIllumination(calculationDate);
        var moonPhase = MoonCalc.GetMoonPhase(calculationDate, lat, lng);

        return new AstronomyDayInfo
        {
            Date = date.Date,
            LocationName = geo.CityName,
            Sunrise = sunrise,
            Sunset = sunset,
            MoonPhaseIndex = moonIllum.Phase,
            MoonPhaseName = MoonPhaseHelper.GetPhaseName(moonIllum.Phase),
            MoonIlluminationFraction = moonIllum.Fraction,
            MoonRise = moonPhase.Rise?.ToLocalTime(),
            MoonSet = moonPhase.Set?.ToLocalTime(),
            MoonAlwaysUp = moonPhase.AlwaysUp,
            MoonAlwaysDown = moonPhase.AlwaysDown,
            NameDays = NameDaysCatalog.GetNameDays(date.Day, date.Month)
        };
    }
}
