namespace MauiMudBlazor.Data.Helpers;

public static class ValidationHelper
{
    public static string ValidateAndTrim(string value, string fieldName)
    {
        var trimmed = value.Trim();
        return string.IsNullOrWhiteSpace(trimmed)
            ? throw new ArgumentException($"{fieldName} cannot be empty.", fieldName)
            : trimmed;
    }

    public static string? ValidateAndTrimNullable(string? value, string fieldName)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
