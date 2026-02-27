using System.Net.Http.Json;
using System.Text.Json;
using GeminiApp.Models;

namespace GeminiApp.Services;

public interface IGeminiService
{
    Task<string> SendMessageAsync(
        List<GeminiContent> history,
        string userMessage,
        string? base64Image = null,
        string? imageMimeType = null,
        CancellationToken ct = default);
}

public class GeminiService : IGeminiService
{
    private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/";
    private readonly HttpClient _http;
    private readonly ISettingsService _settings;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public GeminiService(HttpClient http, ISettingsService settings)
    {
        _http = http;
        _settings = settings;
    }

    public async Task<string> SendMessageAsync(
        List<GeminiContent> history,
        string userMessage,
        string? base64Image = null,
        string? imageMimeType = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            throw new InvalidOperationException("API Key not configured. Please go to Settings.");

        var newContent = new GeminiContent { Role = "user" };

        if (!string.IsNullOrEmpty(base64Image))
        {
            newContent.Parts.Add(new GeminiPart
            {
                InlineData = new InlineData
                {
                    MimeType = imageMimeType ?? "image/jpeg",
                    Data = base64Image
                }
            });
        }

        if (!string.IsNullOrWhiteSpace(userMessage))
            newContent.Parts.Add(new GeminiPart { Text = userMessage });

        var contents = new List<GeminiContent>(history) { newContent };
        var request = new GeminiRequest
        {
            Contents = contents,
            GenerationConfig = new GenerationConfig { MaxOutputTokens = 2048 }
        };

        var model = _settings.SelectedModel;
        var url = $"{BaseUrl}{model}:generateContent?key={_settings.ApiKey}";

        var response = await _http.PostAsJsonAsync(url, request, _jsonOptions, ct);
        var json = await response.Content.ReadAsStringAsync(ct);

        if (string.IsNullOrWhiteSpace(json))
            throw new Exception("La API devolvió respuesta vacía");

        var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(json, _jsonOptions);

        if (geminiResponse?.Error is not null)
            throw new Exception($"Gemini API error: {geminiResponse.Error.Message}");

        var text = geminiResponse?.Candidates?.FirstOrDefault()
            ?.Content?.Parts?.FirstOrDefault()?.Text;

        return text ?? "No response received.";
    }
}