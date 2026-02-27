using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GeminiApp.Models;
using GeminiApp.Services;

namespace GeminiApp.PageModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settings;

    public ObservableCollection<GeminiModel> AvailableModels { get; } =
 [
     new GeminiModel { Id = "gemini-2.5-flash",    DisplayName = "Gemini 2.5 Flash" },
    new GeminiModel { Id = "gemini-2.5-pro",    DisplayName = "Gemini 2.5 Pro" },
    new GeminiModel { Id = "gemini-2.0-flash",    DisplayName = "Gemini 2.0 Flash" },
    new GeminiModel { Id = "gemini-2.0-flash-001",      DisplayName = "Gemini 2.0 Flash 001" },
    new GeminiModel { Id = "gemini-2.5-pro-preview-tts", DisplayName = "Gemini 2.5 Pro Preview TTS" },
];

    [ObservableProperty]
    private string _apiKey = string.Empty;

    [ObservableProperty]
    private GeminiModel? _selectedModel;

   

    [ObservableProperty]
    private bool _ttsEnabled;

    [ObservableProperty]
    private bool _apiKeyVisible;

    [ObservableProperty]
    private string _saveMessage = string.Empty;
    [ObservableProperty]          
    private bool _isSaved;

    public SettingsViewModel(ISettingsService settings)
    {
        _settings = settings;
        Load();
    }

    private void Load()
    {
        ApiKey      = _settings.ApiKey;
        
        TtsEnabled  = _settings.TtsEnabled;
        SelectedModel = AvailableModels
            .FirstOrDefault(m => m.Id == _settings.SelectedModel)
            ?? AvailableModels[0];
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        _settings.ApiKey = ApiKey.Trim();
        _settings.SelectedModel = SelectedModel?.Id ?? AvailableModels[0].Id;
        _settings.TtsEnabled = TtsEnabled;

        IsSaved = true;        
        SaveMessage = "✓ Guardado";
        await Task.Delay(2000);
        IsSaved = false;       
        SaveMessage = string.Empty;
    }

    [RelayCommand]
    private void ToggleApiKeyVisibility() => ApiKeyVisible = !ApiKeyVisible;
}
