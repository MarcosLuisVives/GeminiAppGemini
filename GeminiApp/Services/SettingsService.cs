namespace GeminiApp.Services;

public interface ISettingsService
{
    string ApiKey { get; set; }
    string SelectedModel { get; set; }
    bool TtsEnabled { get; set; }
}

public class SettingsService : ISettingsService
{
    private const string KeyApiKey       = "gemini_api_key";
    private const string KeyModel        = "gemini_model";
    private const string KeyTtsEnabled   = "tts_enabled";

    public string ApiKey
    {
        get => Preferences.Default.Get(KeyApiKey, string.Empty);
        set => Preferences.Default.Set(KeyApiKey, value);
    }

    public string SelectedModel
    {
        get => Preferences.Default.Get(KeyModel, "gemini-2.0-flash");
        set => Preferences.Default.Set(KeyModel, value);
    }

    public bool TtsEnabled
    {
        get => Preferences.Default.Get(KeyTtsEnabled, true);
        set => Preferences.Default.Set(KeyTtsEnabled, value);
    }
}
