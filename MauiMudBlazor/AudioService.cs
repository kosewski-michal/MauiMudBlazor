using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Services.Interfaces;
using Plugin.Maui.Audio;

namespace MauiMudBlazor;

public class AudioService(IAudioManager audioManager, IAppSettingsService appSettings)
    : IAudioService, IDisposable
{
    // Keep streams to prevent GC from collecting them while player is using them
    private readonly List<Stream> _ownedStreams = [];

    private bool _initialized;
    private IAudioPlayer? _softClickPlayer;
    private IAudioPlayer? _thudPlayer;

    public async Task InitializeAsync()
    {
        if (_initialized) return;

        _softClickPlayer = audioManager.CreatePlayer(await LoadAudioAsync("soft_click.mp3"));
        _thudPlayer = audioManager.CreatePlayer(await LoadAudioAsync("thud.mp3"));

        _initialized = true;
    }

    public async Task PlaySoftClickSoundAsync()
    {
        if (!_initialized || _softClickPlayer == null) return;
        if (!appSettings.SoundEnabled) return;

        await Task.Run(() => _softClickPlayer.Play());
    }

    public async Task PlayThudSoundAsync()
    {
        if (!_initialized || _thudPlayer == null) return;
        if (!appSettings.SoundEnabled) return;

        await Task.Run(() => _thudPlayer.Play());
    }

    public void Dispose()
    {
        _softClickPlayer?.Dispose();
        _thudPlayer?.Dispose();
        foreach (var stream in _ownedStreams) stream.Dispose();
    }

    private async Task<Stream> LoadAudioAsync(string fileName)
    {
        try
        {
            await using var stream = await FileSystem.OpenAppPackageFileAsync(fileName);
            var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;
            _ownedStreams.Add(memoryStream);
            return memoryStream;
        }
        catch
        {
            // Return empty stream if file not found
            return new MemoryStream();
        }
    }
}
