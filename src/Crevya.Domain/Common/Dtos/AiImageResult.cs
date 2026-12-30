namespace Crevya.Domain.Common.Dtos;

public sealed record AiImageResult(
    byte[] ImageBytes,
    string MimeType,
    string ProviderName);
