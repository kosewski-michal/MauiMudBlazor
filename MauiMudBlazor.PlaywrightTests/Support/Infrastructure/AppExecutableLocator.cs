namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class AppExecutableLocator
{
    private const string ExeName = "MauiMudBlazor.App.exe";
    private const string AppTfm = "net10.0-windows10.0.19041.0";

    public static string Resolve(string configuration = "Debug")
    {
        var repoRoot = FindRepoRoot();
        var candidates = new[]
        {
            Path.Combine(repoRoot, "MauiMudBlazor", "bin", configuration, AppTfm, "win-x64", ExeName),
            Path.Combine(repoRoot, "MauiMudBlazor", "bin", configuration, AppTfm, "win10-x64", ExeName),
            Path.Combine(repoRoot, "MauiMudBlazor", "bin", configuration, AppTfm, ExeName),
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
                return Path.GetFullPath(candidate);
        }

        throw new FileNotFoundException(
            $"Could not find {ExeName}. Build the app first: dotnet build MauiMudBlazor/MauiMudBlazor.App.csproj -f {AppTfm} -c {configuration}",
            candidates[0]);
    }

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "MauiMudBlazor.sln")))
                return directory.FullName;

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate repository root (MauiMudBlazor.sln).");
    }
}
