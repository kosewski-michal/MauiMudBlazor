using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Astronomy.Components;

public partial class AstronomyErrorBoundary : ErrorBoundaryBase
{
    [Parameter] public string? SectionName { get; set; }

    private string? _errorDetails;

    private string ErrorHeading =>
        string.IsNullOrWhiteSpace(SectionName)
            ? AppLabels.AstronomyErrorGeneric
            : string.Format(AppLabels.AstronomyErrorWithDetails, SectionName);

    protected override Task OnErrorAsync(Exception exception)
    {
        _errorDetails = FormatExceptionDetails(exception, SectionName ?? AppLabels.SunMoonTitle);
        return Task.CompletedTask;
    }

    private void RecoverFromError()
    {
        _errorDetails = null;
        Recover();
    }

    internal void ReportError(Exception exception, string context)
    {
        _errorDetails = FormatExceptionDetails(exception, context);
        StateHasChanged();
    }

    internal static string FormatExceptionDetails(Exception ex, string context)
    {
        var sb = new StringBuilder();
        sb.Append('[').Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", AppLabels.Culture)).Append("] ");
        sb.AppendLine(context);
        sb.AppendLine(new string('─', 60));
        sb.AppendLine(ex.ToString());

        if (ex.StackTrace is not null)
        {
            sb.AppendLine();
            sb.AppendLine("Stack trace:");
            sb.AppendLine(ex.StackTrace);
        }

        var inner = ex.InnerException;
        var depth = 1;
        while (inner is not null)
        {
            sb.AppendLine();
            sb.AppendLine($"Inner exception [{depth}] ({inner.GetType().FullName}):");
            sb.AppendLine(inner.Message);
            if (inner.StackTrace is not null)
                sb.AppendLine(inner.StackTrace);
            inner = inner.InnerException;
            depth++;
        }

        return sb.ToString();
    }
}
