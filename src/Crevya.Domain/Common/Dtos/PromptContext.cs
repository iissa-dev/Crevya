namespace Crevya.Domain.Common.Dtos;

public sealed record PromptContext(
    BrandProfile Brand,
    ContentType ContentType,
    IReadOnlyList<SocialPlatform> Platforms,
    ContentLength ContentLength,
    ToneOfVoice ToneOfVoice,
    ContentLanguage ContentLanguage,
    string UserPrompt,
    bool HasImage = false,
    bool GenerateImages = false);
