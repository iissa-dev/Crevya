namespace Crevya.Application.Common.Interfaces;

public interface IAiImageProvider
{
    string ProviderName { get; }
    bool IsEnabled { get; }

    Task<Result<AiImageResult>> GenerateImageAsync(
        AiImageRequest request,
        CancellationToken cancellationToken = default);
}
