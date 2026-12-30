namespace Crevya.Domain.Common.Dtos;

public sealed record GenerationOptions(
    ContentType ContentType,
    SocialPlatform Platform,
    ContentLength ContentLength,
    ToneOfVoice ToneOfVoice,
    ContentLanguage ContentLanguage);

