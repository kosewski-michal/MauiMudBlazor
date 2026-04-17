namespace MauiMudBlazor.Shared.Services.Implementations;

using MauiMudBlazor.Shared.Services.Interfaces;

public class TestBannerStateService : ITestBannerStateService
{
    private string? _currentTest;
    private string? _currentStep;
    private bool _isActive;

    public string? CurrentTest => _currentTest;
    public string? CurrentStep => _currentStep;
    public bool IsActive => _isActive;
    
    public event EventHandler? StateChanged;

    public void SetTestStep(string testName, string stepDescription)
    {
        _currentTest = testName;
        _currentStep = stepDescription;
        _isActive = true;
        NotifyChanged();
    }

    public void UpdateStep(string stepDescription)
    {
        _currentStep = stepDescription;
        NotifyChanged();
    }

    public void Clear()
    {
        _currentTest = null;
        _currentStep = null;
        _isActive = false;
        NotifyChanged();
    }

    private void NotifyChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
}
