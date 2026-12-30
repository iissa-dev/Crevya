namespace Crevya.Domain.Common.Dtos;

public sealed record AiPromptRequest(
    string SystemPrompt,
    string UserPrompt,
    byte[]? ImageBytes = null,
    string? ImageMimeType = null,
    bool ExpectJson = true,
    double Temperature = 0.7)
{
    public bool HasImage => ImageBytes is { Length: > 0 };
}
