using MauiMudBlazor.Features.Astronomy.Models;

namespace MauiMudBlazor.Features.Astronomy.Services.Interfaces;

public interface IAstronomyService
{
    AstronomyDayInfo GetDayInfo(DateTime date);
}
