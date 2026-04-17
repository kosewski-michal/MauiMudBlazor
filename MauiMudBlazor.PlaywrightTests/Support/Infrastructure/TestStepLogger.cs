using System.Diagnostics;
using System.Text.Json;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class TestStepLogger
{
    private static readonly object LockObject = new();
    private static string? CurrentTest;
    private static readonly string LogFile = Path.Combine(
        Path.GetTempPath(),
        "mauimudblazor-tests",
        $"test_steps_{DateTime.Now:yyyyMMdd_HHmmss}.log");
    private static readonly string OperationReportFile = GetOperationReportPath();
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    static TestStepLogger()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(LogFile)!);
        Directory.CreateDirectory(Path.GetDirectoryName(OperationReportFile)!);
        Console.WriteLine($"[REPORT] Operation log: {OperationReportFile}");
    }

    public static void LogStepStart(string stepName)
    {
        var message = $"[{DateTimeOffset.Now:HH:mm:ss.fff}] [START] {stepName}";
        lock (LockObject)
        {
            Console.WriteLine(message);
            File.AppendAllText(LogFile, message + Environment.NewLine);
        }
    }

    public static void LogStepEnd(
        string stepName,
        TimeSpan duration,
        bool succeeded = true,
        Exception? exception = null)
    {
        lock (LockObject)
        {
            var status = succeeded ? "PASS" : "FAIL";
            var durationMs = Math.Round(duration.TotalMilliseconds, 3);
            var warning = duration.TotalSeconds >= 10 ? " SLOW" : duration.TotalSeconds >= 5 ? " WARN" : string.Empty;
            var error = exception is null ? string.Empty : $" | {exception.GetType().Name}: {exception.Message}";
            var message =
                $"[{DateTimeOffset.Now:HH:mm:ss.fff}] [{status}] {stepName} - {durationMs}ms{warning}{error}";
            Console.WriteLine(message);
            File.AppendAllText(LogFile, message + Environment.NewLine);
        }
    }

    public static void SetTestContext(string testName)
    {
        lock (LockObject)
            CurrentTest = testName;
    }

    public static void ClearTestContext()
    {
        lock (LockObject)
            CurrentTest = null;
    }

    public static async Task<T> MeasureAsync<T>(string stepName, Func<Task<T>> action)
    {
        LogStepStart(stepName);
        var sw = Stopwatch.StartNew();
        try
        {
            var result = await action();
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception: null);
            return result;
        }
        catch (Exception exception)
        {
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception);
            throw;
        }
    }

    public static async Task MeasureAsync(string stepName, Func<Task> action)
    {
        LogStepStart(stepName);
        var sw = Stopwatch.StartNew();
        try
        {
            await action();
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception: null);
        }
        catch (Exception exception)
        {
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception);
            throw;
        }
    }

    public static T Measure<T>(string stepName, Func<T> action)
    {
        LogStepStart(stepName);
        var sw = Stopwatch.StartNew();
        try
        {
            var result = action();
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception: null);
            return result;
        }
        catch (Exception exception)
        {
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception);
            throw;
        }
    }

    public static void Measure(string stepName, Action action)
    {
        LogStepStart(stepName);
        var sw = Stopwatch.StartNew();
        try
        {
            action();
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception: null);
        }
        catch (Exception exception)
        {
            sw.Stop();
            LogOperation(stepName, sw.Elapsed, exception);
            throw;
        }
    }

    public static string GetLogFile() => LogFile;

    public static string GetOperationReportFile() => OperationReportFile;

    private static string GetOperationReportPath()
    {
        var configuredPath = Environment.GetEnvironmentVariable("PLAYWRIGHT_OPERATION_LOG_PATH");
        if (!string.IsNullOrWhiteSpace(configuredPath))
            return Path.GetFullPath(configuredPath);

        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "MauiMudBlazor.PlaywrightTests.csproj")))
            {
                return Path.Combine(
                    directory.FullName,
                    "artifacts",
                    "reports",
                    $"operations_{DateTime.Now:yyyyMMdd_HHmmss}.jsonl");
            }

            directory = directory.Parent;
        }

        return Path.Combine(
            Path.GetTempPath(),
            "mauimudblazor-tests",
            $"operations_{DateTime.Now:yyyyMMdd_HHmmss}.jsonl");
    }

    private static void LogOperation(string stepName, TimeSpan duration, Exception? exception)
    {
        var entry = new OperationLogEntry(
            DateTimeOffset.UtcNow,
            GetCurrentTest(),
            Environment.GetEnvironmentVariable("PLAYWRIGHT_TARGET") ?? "maui",
            stepName,
            exception is null ? "passed" : "failed",
            Math.Round(duration.TotalMilliseconds, 3),
            exception?.GetType().FullName,
            exception?.Message);

        lock (LockObject)
        {
            File.AppendAllText(
                OperationReportFile,
                JsonSerializer.Serialize(entry, JsonOptions) + Environment.NewLine);
        }

        LogStepEnd(stepName, duration, exception is null, exception);
    }

    private sealed record OperationLogEntry(
        DateTimeOffset TimestampUtc,
        string TestName,
        string Target,
        string Operation,
        string Status,
        double DurationMs,
        string? ExceptionType,
        string? Error);

    private static string GetCurrentTest()
    {
        lock (LockObject)
            return CurrentTest ?? "Unscoped";
    }
}
