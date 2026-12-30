namespace Crevya.Infrastructure.Ai.Providers;

public sealed class MockImageProvider : IAiImageProvider
{
    private static readonly byte[] PlaceholderPng = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=");

    public string ProviderName => "Mock";
    public bool IsEnabled => true;

    public Task<Result<AiImageResult>> GenerateImageAsync(
        AiImageRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Prompt))
            return Task.FromResult(Result.Failure<AiImageResult>(AiErrors.InvalidRequest));

        return Task.FromResult(Result.Success(new AiImageResult(PlaceholderPng, "image/png", ProviderName)));
    }
}
