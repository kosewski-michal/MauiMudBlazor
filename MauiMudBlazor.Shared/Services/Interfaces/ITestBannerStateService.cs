namespace MauiMudBlazor.Shared.Services.Interfaces;

public interface ITestBannerStateService
{
    string? CurrentTest { get; }
    string? CurrentStep { get; }
    bool IsActive { get; }
    
    event EventHandler? StateChanged;

    void SetTestStep(string testName, string stepDescription);
    void UpdateStep(string stepDescription);
    void Clear();
}
