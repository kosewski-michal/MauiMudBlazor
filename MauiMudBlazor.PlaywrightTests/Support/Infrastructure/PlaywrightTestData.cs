using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class PlaywrightTestData
{
    public static string UniqueText(string prefix)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var text = $"{prefix} {suffix}";
        return text.Length <= 64 ? text : text[..64];
    }

    public static AddEntryDialogAction WithUniqueEntry(AddEntryDialogAction action, string prefix) =>
        action with { EntryText = UniqueText(prefix) };
}
