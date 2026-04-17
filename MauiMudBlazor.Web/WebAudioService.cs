using MauiMudBlazor.Services;

namespace MauiMudBlazor.Web;

public sealed class WebAudioService : IAudioService
{
    public Task InitializeAsync() => Task.CompletedTask;
    public Task PlaySoftClickSoundAsync() => Task.CompletedTask;
    public Task PlayThudSoundAsync() => Task.CompletedTask;
}
