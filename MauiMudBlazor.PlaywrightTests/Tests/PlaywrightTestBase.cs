using System.Reflection;
using System.Runtime.CompilerServices;
using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests;

[CollectionDefinition(nameof(PlaywrightTestCollection))]
public sealed class PlaywrightTestCollection : ICollectionFixture<PlaywrightAppFixture>;

/// <summary>
/// Base class for Playwright tests with banner support and step logging.
/// Automatically sets test name and step in TestStepBanner with timing logs.
/// </summary>
public abstract class PlaywrightTestBase
{
    private static readonly object ProgressLock = new();
    private static readonly Dictionary<Type, int> TotalTestsByClass = [];
    private static readonly Dictionary<Type, int> StartedTestsByClass = [];
    private static readonly Dictionary<(Type TestClass, string TestMethod), int> TestProgress = [];

    protected readonly PlaywrightAppFixture Fixture;

    protected PlaywrightTestBase(PlaywrightAppFixture fixture)
    {
        Fixture = fixture;
    }

    /// <summary>
    /// Set test step and display in banner. Logs start of step.
    /// </summary>
    protected async Task SetTestStepAsync(
        string stepDescription,
        [CallerMemberName] string testMethodName = "")
    {
        var testClass = GetType();
        var testClassName = testClass.Name;
        var (current, total) = GetTestProgress(testClass, testMethodName);
        var displayedTestName = $"{testClassName} {current}/{total}";

        TestStepLogger.SetTestContext($"{testClass.FullName}.{testMethodName}");
        TestStepLogger.LogStepStart($"{displayedTestName}: {stepDescription}");
        await TestBannerHelper.SetTestStepAsync(Fixture.Page, displayedTestName, stepDescription);
    }

    /// <summary>
    /// Update test step description in banner. Logs step update.
    /// </summary>
    protected async Task UpdateTestStepAsync(string stepDescription)
    {
        TestStepLogger.LogStepStart($"→ {stepDescription}");
        await TestBannerHelper.UpdateTestStepAsync(Fixture.Page, stepDescription);
    }

    /// <summary>
    /// Clear banner after test completes. Logs completion.
    /// </summary>
    protected async Task ClearBannerAsync()
    {
        try
        {
            await TestStepLogger.MeasureAsync(
                "Clear test banner",
                () => TestBannerHelper.ClearTestBannerAsync(Fixture.Page));
        }
        finally
        {
            TestStepLogger.ClearTestContext();
        }
    }

    /// <summary>
    /// Measure and log timing of an async action.
    /// </summary>
    protected async Task<T> MeasureAsync<T>(string stepDescription, Func<Task<T>> action)
    {
        return await TestStepLogger.MeasureAsync(stepDescription, action);
    }

    /// <summary>
    /// Measure and log timing of an async action.
    /// </summary>
    protected async Task MeasureAsync(string stepDescription, Func<Task> action)
    {
        await TestStepLogger.MeasureAsync(stepDescription, action);
    }

    private static (int Current, int Total) GetTestProgress(Type testClass, string testMethodName)
    {
        lock (ProgressLock)
        {
            if (!TotalTestsByClass.TryGetValue(testClass, out var total))
            {
                total = testClass
                    .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                    .Count(method => method.IsDefined(typeof(FactAttribute), inherit: true));
                TotalTestsByClass.Add(testClass, total);
            }

            var testKey = (testClass, testMethodName);
            if (!TestProgress.TryGetValue(testKey, out var current))
            {
                current = StartedTestsByClass.GetValueOrDefault(testClass) + 1;
                StartedTestsByClass[testClass] = current;
                TestProgress.Add(testKey, current);
            }

            return (current, total);
        }
    }
}
