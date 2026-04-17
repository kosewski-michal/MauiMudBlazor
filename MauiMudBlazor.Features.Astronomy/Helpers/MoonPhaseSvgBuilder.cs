using System.Globalization;
using System.Text;

namespace MauiMudBlazor.Features.Astronomy.Helpers;

/// <summary>
/// Renders moon phase SVG using the terminator ellipse algorithm
/// (see sen-ltd/moon-phase and SunCalc phase 0–1 cycle position).
/// </summary>
public static class MoonPhaseSvgBuilder
{
    private const double Size = 88;
    private const double Radius = 36;
    private const string LitFill = "#e8ecf4";
    private const string ShadowFill = "#3d4d66";
    private const string RingStroke = "#5c7cfa";
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <param name="phase">Cycle position 0–1 (0=new, 0.25=first quarter, 0.5=full, 0.75=last quarter).</param>
    public static string Build(double phase)
    {
        phase = ((phase % 1) + 1) % 1;

        var cx = Size / 2;
        var cy = Size / 2;
        var clipId = $"moon-clip-{F(phase)}".Replace(".", "-", StringComparison.Ordinal);

        var sb = new StringBuilder();
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 ")
          .Append(F(Size)).Append(' ').Append(F(Size))
          .Append("\" width=\"").Append(F(Size)).Append("\" height=\"").Append(F(Size))
          .Append("\" role=\"img\" aria-hidden=\"true\">");

        sb.Append("<defs><clipPath id=\"").Append(clipId).Append("\"><circle cx=\"")
          .Append(F(cx)).Append("\" cy=\"").Append(F(cy)).Append("\" r=\"").Append(F(Radius))
          .Append("\"/></clipPath></defs>");

        sb.Append("<circle cx=\"").Append(F(cx)).Append("\" cy=\"").Append(F(cy))
          .Append("\" r=\"").Append(F(Radius + 1)).Append("\" fill=\"none\" stroke=\"")
          .Append(RingStroke).Append("\" stroke-width=\"1\" opacity=\"0.5\"/>");

        sb.Append("<g clip-path=\"url(#").Append(clipId).Append(")\">");
        AppendDisc(sb, cx, cy, Radius, ShadowFill);
        AppendLitRegion(sb, cx, cy, Radius, phase);
        sb.Append("</g></svg>");
        return sb.ToString();
    }

    private static void AppendLitRegion(StringBuilder sb, double cx, double cy, double r, double phase)
    {
        if (phase < 0.001 || phase > 0.999)
            return;

        if (Math.Abs(phase - 0.5) < 0.001)
        {
            AppendDisc(sb, cx, cy, r, LitFill);
            return;
        }

        var cosPhase = Math.Cos(2 * Math.PI * phase);
        var minor = Math.Abs(cosPhase) * r;
        var waxing = phase < 0.5;
        var outerSweep = waxing ? 1 : 0;
        var innerSweep = cosPhase < 0 ? 1 : 0;

        if (minor < 0.5)
        {
            AppendHalfLit(sb, cx, cy, r, waxing);
            return;
        }

        sb.Append("<path d=\"M ").Append(F(cx)).Append(' ').Append(F(cy - r))
          .Append(" A ").Append(F(r)).Append(' ').Append(F(r)).Append(" 0 0 ").Append(outerSweep)
          .Append(' ').Append(F(cx)).Append(' ').Append(F(cy + r))
          .Append(" A ").Append(F(minor)).Append(' ').Append(F(r)).Append(" 0 0 ").Append(innerSweep)
          .Append(' ').Append(F(cx)).Append(' ').Append(F(cy - r))
          .Append(" Z\" fill=\"").Append(LitFill).Append("\"/>");
    }

    private static void AppendHalfLit(StringBuilder sb, double cx, double cy, double r, bool rightSideLit)
    {
        var sweep = rightSideLit ? 1 : 0;

        sb.Append("<path d=\"M ").Append(F(cx)).Append(' ').Append(F(cy - r))
          .Append(" L ").Append(F(cx)).Append(' ').Append(F(cy + r))
          .Append(" A ").Append(F(r)).Append(' ').Append(F(r)).Append(" 0 0 ").Append(sweep)
          .Append(' ').Append(F(cx)).Append(' ').Append(F(cy - r))
          .Append("\" fill=\"").Append(LitFill).Append("\"/>");
    }

    private static void AppendDisc(StringBuilder sb, double x, double y, double rad, string fill) =>
        sb.Append("<circle cx=\"").Append(F(x)).Append("\" cy=\"").Append(F(y))
          .Append("\" r=\"").Append(F(rad)).Append("\" fill=\"").Append(fill).Append("\"/>");

    private static string F(double v) => v.ToString("0.##", Inv);
}
