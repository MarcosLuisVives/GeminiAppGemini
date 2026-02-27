using CommunityToolkit.Maui.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GeminiApp.Models;
using GeminiApp.Services;
using System.Collections.ObjectModel;

namespace GeminiApp.PageModels;

public partial class ChatViewModel : ObservableObject
{
    private readonly IGeminiService _gemini;
    private readonly ITtsService    _tts;
    private readonly ISettingsService _settings;

    private readonly List<GeminiContent> _history = [];

    public ObservableCollection<ChatMessage> Messages { get; } = [];

    [ObservableProperty]
    private string _userInput = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isRecording;

    [ObservableProperty]
    private string _statusText = "Listo";

    [ObservableProperty]
    private ImageSource? _selectedImage;

    private string? _selectedImageBase64;
    private string? _selectedImageMimeType;

    private CancellationTokenSource? _sendCts;

    public ChatViewModel(IGeminiService gemini, ITtsService tts, ISettingsService settings)
    {
        _gemini   = gemini;
        _tts      = tts;
        _settings = settings;
    }


    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendAsync()
    {
        var text = UserInput.Trim();
        if (string.IsNullOrWhiteSpace(text) && SelectedImage is null) return;

        _sendCts = new CancellationTokenSource();

        var userMsg = new ChatMessage
        {
            Text        = text,
            IsUser      = true,
            HasImage    = SelectedImage is not null,
            ImageSource = SelectedImage
        };
        Messages.Add(userMsg);

        _history.Add(new GeminiContent
        {
            Role  = "user",
            Parts = [new GeminiPart { Text = text }]
        });

        UserInput = string.Empty;
        var imgBase64  = _selectedImageBase64;
        var imgMime    = _selectedImageMimeType;
        ClearImage();

        IsBusy     = true;
        StatusText = "Pensando...";

        var typingMsg = new ChatMessage { Text = "...", IsUser = false };
        Messages.Add(typingMsg);

        try
        {
            var response = await _gemini.SendMessageAsync(
                _history, text, imgBase64, imgMime, _sendCts.Token);

            Messages.Remove(typingMsg);
            var botMsg = new ChatMessage { Text = response, IsUser = false };
            Messages.Add(botMsg);

            _history.Add(new GeminiContent
            {
                Role  = "model",
                Parts = [new GeminiPart { Text = response }]
            });

            StatusText = "Listo";

            if (_settings.TtsEnabled)
                await _tts.SpeakAsync(response);
        }
        catch (OperationCanceledException)
        {
            Messages.Remove(typingMsg);
            StatusText = "Cancelado";
        }
        catch (Exception ex)
        {
            Messages.Remove(typingMsg);
            Messages.Add(new ChatMessage
            {
                Text    = $"Error: {ex.Message}",
                IsUser  = false,
                IsError = true
            });
            StatusText = "Error";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanSend() => !IsBusy;


    [RelayCommand]
    private void Cancel()
    {
        _sendCts?.Cancel();
        _tts.Stop();
    }


    [RelayCommand]
    private void ClearChat()
    {
        Messages.Clear();
        _history.Clear();
        _tts.Stop();
        StatusText = "Listo";
    }


    [RelayCommand]
    private async Task ToggleDictationAsync()
    {
        if (IsRecording)
        {
            IsRecording = false;
            StatusText = "Listo";
            await SpeechToText.Default.StopListenAsync(CancellationToken.None);
            return;
        }

        var status = await Permissions.RequestAsync<Permissions.Microphone>();
        if (status != PermissionStatus.Granted)
        {
            await Application.Current!.MainPage!.DisplayAlert("Permiso denegado",
                "Se necesita acceso al micrófono.", "OK");
            return;
        }

        IsRecording = true;
        StatusText = "Escuchando...";

        try
        {
            var speechToText = SpeechToText.Default;

            speechToText.RecognitionResultUpdated += OnRecognitionUpdated;
            speechToText.RecognitionResultCompleted += OnRecognitionCompleted;

            var options = new SpeechToTextOptions
            {
                Culture = System.Globalization.CultureInfo.CurrentCulture
            };

            await speechToText.StartListenAsync(
                options,
                CancellationToken.None);
        }
        catch (Exception ex)
        {
            StatusText = $"Error STT: {ex.Message}";
            IsRecording = false;
        }
    }

    private void OnRecognitionUpdated(object? sender, SpeechToTextRecognitionResultUpdatedEventArgs e)
    {
        UserInput = e.RecognitionResult;
    }

    private void OnRecognitionCompleted(object? sender, SpeechToTextRecognitionResultCompletedEventArgs e)
    {
        var speechToText = CommunityToolkit.Maui.Media.SpeechToText.Default;
        speechToText.RecognitionResultUpdated -= OnRecognitionUpdated;
        speechToText.RecognitionResultCompleted -= OnRecognitionCompleted;

        if (e.RecognitionResult.IsSuccessful)
            UserInput = e.RecognitionResult.Text;

        IsRecording = false;
        StatusText = "Listo";
    }


    [RelayCommand]
    private async Task PickImageAsync()
    {
        try
        {
            var result = await MediaPicker.Default.PickPhotoAsync();
            if (result is null) return;
            await LoadImageAsync(result);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await Shell.Current.DisplayAlert("Permiso denegado",
                    "Se necesita acceso a la cámara.", "OK");
                return;
            }

            var result = await MediaPicker.Default.CapturePhotoAsync();
            if (result is null) return;
            await LoadImageAsync(result);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async Task LoadImageAsync(FileResult result)
    {
        using var stream = await result.OpenReadAsync();
        using var ms     = new MemoryStream();
        await stream.CopyToAsync(ms);
        var bytes = ms.ToArray();

        _selectedImageBase64  = Convert.ToBase64String(bytes);
        _selectedImageMimeType = result.ContentType ?? "image/jpeg";

        SelectedImage = ImageSource.FromStream(() => new MemoryStream(bytes));
    }

    [RelayCommand]
    private void ClearImage()
    {
        SelectedImage          = null;
        _selectedImageBase64   = null;
        _selectedImageMimeType = null;
    }


    public bool TtsEnabled
    {
        get => _settings.TtsEnabled;
        set
        {
            if (_settings.TtsEnabled == value) return;
            _settings.TtsEnabled = value;
            if (!value) _tts.Stop();
            OnPropertyChanged();
        }
    }
}
