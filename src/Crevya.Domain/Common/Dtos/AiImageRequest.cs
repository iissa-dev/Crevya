namespace Crevya.Domain.Common.Dtos;

public sealed record AiImageRequest(
    string Prompt,
    string AspectRatio = "1:1",
    byte[]? ReferenceImageBytes = null);
