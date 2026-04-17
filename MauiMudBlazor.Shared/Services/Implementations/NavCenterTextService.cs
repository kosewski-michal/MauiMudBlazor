namespace MauiMudBlazor.Shared.Services.Implementations;

public class NavCenterTextService
{
    private string _centerText = string.Empty;
    private string? _chipText = null;
    private int _taskCount = 0;

    public string CenterText
    {
        get => _centerText;
        set
        {
            _centerText = value;
            OnChanged?.Invoke();
        }
    }

    public string? ChipText
    {
        get => _chipText;
        set
        {
            _chipText = value;
            OnChanged?.Invoke();
        }
    }

    public int TaskCount
    {
        get => _taskCount;
        set
        {
            _taskCount = value;
            OnChanged?.Invoke();
        }
    }

    public event Action? OnChanged;

    public void Clear()
    {
        CenterText = string.Empty;
        ChipText = null;
        TaskCount = 0;
    }
}
