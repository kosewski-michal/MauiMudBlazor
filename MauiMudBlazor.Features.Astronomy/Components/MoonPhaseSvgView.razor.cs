using MauiMudBlazor.Features.Astronomy.Helpers;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Astronomy.Components;

public partial class MoonPhaseSvgView
{
    [Parameter] public double Phase { get; set; }
    [Parameter] public string? AriaLabel { get; set; }

    private MarkupString? _svgMarkup;

    protected override void OnParametersSet()
    {
        var svg = MoonPhaseSvgBuilder.Build(Phase);
        if (!string.IsNullOrEmpty(AriaLabel))
            svg = svg.Replace("aria-hidden=\"true\"", $"aria-label=\"{EscapeXml(AriaLabel)}\"", StringComparison.Ordinal);
        _svgMarkup = new MarkupString(svg);
    }

    private static string EscapeXml(string text) =>
        text.Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal);
}
