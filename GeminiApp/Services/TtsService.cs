namespace GeminiApp.Services;

public interface ITtsService
{
    Task SpeakAsync(string text, CancellationToken ct = default);
    void Stop();
}

public class TtsService : ITtsService
{
    private CancellationTokenSource? _cts;

    public async Task SpeakAsync(string text, CancellationToken ct = default)
    {
        Stop(); 
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);

        var clean = CleanText(text);

        try
        {
            await TextToSpeech.Default.SpeakAsync(clean, new SpeechOptions
            {
                Volume = 1.0f,
                Pitch  = 1.0f
            }, _cts.Token);
        }
        catch (OperationCanceledException) {  }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    private static string CleanText(string input)
    {
        return input
            .Replace("**", "")
            .Replace("__", "")
            .Replace("##", "")
            .Replace("#", "")
            .Replace("`", "")
            .Replace("*", "");
    }
}
