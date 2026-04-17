namespace MauiMudBlazor.Features.Astronomy.Models;

public sealed class AstronomyDayInfo
{
    public required DateTime Date { get; init; }
    public required string LocationName { get; init; }
    public required DateTime Sunrise { get; init; }
    public required DateTime Sunset { get; init; }
    public required double MoonPhaseIndex { get; init; }
    public required string MoonPhaseName { get; init; }
    public required double MoonIlluminationFraction { get; init; }
    public DateTime? MoonRise { get; init; }
    public DateTime? MoonSet { get; init; }
    public bool MoonAlwaysUp { get; init; }
    public bool MoonAlwaysDown { get; init; }
    public string? NameDays { get; init; }
}
