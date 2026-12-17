
using Plugin.Maui.Audio;

namespace IMJF.CannonFodder.MAUI.Services;

public class SoundService
{
    private readonly IAudioManager audioManager;
    private IAudioPlayer? player;
    private Stream? audioStream;

    public SoundService(IAudioManager audioManager)
    {
        this.audioManager = audioManager;
    }

    public async Task PlaySoundAsync(string fileName)
    {
        try
        {
            player?.Stop();
            player?.Dispose();
            audioStream?.Dispose();

            audioStream = await FileSystem.OpenAppPackageFileAsync(fileName);

            player = audioManager.CreatePlayer(audioStream);

            player.Play();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Sound error: {ex}");
        }
    }
}
