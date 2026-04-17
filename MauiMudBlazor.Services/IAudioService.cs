namespace MauiMudBlazor.Services;

public interface IAudioService
{
    Task InitializeAsync();
    Task PlaySoftClickSoundAsync();
    Task PlayThudSoundAsync();
}
