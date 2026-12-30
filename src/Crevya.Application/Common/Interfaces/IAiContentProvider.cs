namespace Crevya.Application.Common.Interfaces;

public interface IAiContentProvider
{
    string ProviderName { get; }
    string ModelName { get; }
    int Priority { get; }
    bool IsEnabled { get; }
    bool SupportsVision { get; }

    Task<Result<AiGenerationResult>> GenerateAsync(
        AiPromptRequest request,
        CancellationToken cancellationToken = default);
}
