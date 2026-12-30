namespace Crevya.Infrastructure.Ai.Options;

public sealed class AiProvidersOptions
{
    public const string SectionName = "AiProviders";

    public int PerProviderTimeoutSeconds { get; init; } = 60;

    public GeminiProviderOptions Gemini { get; init; } = new();

    public ImageProviderOptions Image { get; init; } = new();
}

public sealed class GeminiProviderOptions
{
    public string ApiKey { get; init; } = string.Empty;

    public List<GeminiModelOptions> Models { get; init; } = [];
}

public sealed class GeminiModelOptions
{
    public string ModelName { get; init; } = string.Empty;

    public int Priority { get; init; } = 1;

    public bool Enabled { get; init; } = true;

    public bool SupportsVision { get; init; } = true;
}

public sealed class ImageProviderOptions
{
    public string ActiveProvider { get; init; } = "Mock";
}
