namespace Crevya.Application.Common.Interfaces;

public interface IAiProviderOrchestrator
{
    Task<Result<AiGenerationResult>> GenerateWithFallbackAsync(
        AiPromptRequest request,
        CancellationToken cancellationToken = default);
}
