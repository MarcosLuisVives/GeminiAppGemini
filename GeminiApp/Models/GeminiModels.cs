namespace GeminiApp.Models;

public class GeminiRequest
{
    public List<GeminiContent> Contents { get; set; } = [];
    public GenerationConfig? GenerationConfig { get; set; }
}

public class GeminiContent
{
    public string Role { get; set; } = "user";
    public List<GeminiPart> Parts { get; set; } = [];
}

public class GeminiPart
{
    public string? Text { get; set; }
    public InlineData? InlineData { get; set; }
}

public class InlineData
{
    public string MimeType { get; set; } = "image/jpeg";
    public string Data { get; set; } = string.Empty;
}

public class GenerationConfig
{
    public int MaxOutputTokens { get; set; } = 2048;
}

public class GeminiResponse
{
    public List<GeminiCandidate>? Candidates { get; set; }
    public GeminiError? Error { get; set; }
}

public class GeminiCandidate
{
    public GeminiContent? Content { get; set; }
}

public class GeminiError
{
    public string Message { get; set; } = string.Empty;
}

public class ChatMessage
{
    public string Text { get; set; } = string.Empty;
    public bool IsUser { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public bool HasImage { get; set; }
    public ImageSource? ImageSource { get; set; }
    public bool IsError { get; set; }
    public bool IsBot => !IsUser;
    public string TimeLabel => Timestamp.ToString("HH:mm");
}

public class GeminiModel
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public override string ToString() => DisplayName;
}