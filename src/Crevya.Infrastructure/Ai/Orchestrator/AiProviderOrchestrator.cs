namespace Crevya.Infrastructure.Ai.Orchestrator;

public sealed class AiProviderOrchestrator(
    IEnumerable<IAiContentProvider> providers,
    IApplicationDbContext dbContext,
    IOptions<AiProvidersOptions> options,
    ILogger<AiProviderOrchestrator> logger) : IAiProviderOrchestrator
{
    private const int MaxErrorLength = 1000;

    public async Task<Result<AiGenerationResult>> GenerateWithFallbackAsync(
        AiPromptRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.UserPrompt))
            return Result.Failure<AiGenerationResult>(AiErrors.InvalidRequest);

        var enabledProviders = providers.Where(p => p.IsEnabled).ToList();
        if (enabledProviders.Count == 0)
            return Result.Failure<AiGenerationResult>(AiErrors.NoAvailableProvider);

        if (request.HasImage)
        {
            enabledProviders = [.. enabledProviders.Where(p => p.SupportsVision)];
            if (enabledProviders.Count == 0)
                return Result.Failure<AiGenerationResult>(AiErrors.NoVisionProvider);
        }

        var orderedProviders = enabledProviders.OrderBy(p => p.Priority).ToList();
        var timeoutSeconds = options.Value.PerProviderTimeoutSeconds > 0
            ? options.Value.PerProviderTimeoutSeconds
            : 25;

        foreach (var provider in orderedProviders)
        {
            var stopwatch = Stopwatch.StartNew();
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

            try
            {
                var result = await provider.GenerateAsync(request, timeoutCts.Token);
                stopwatch.Stop();

                if (result.IsSuccess)
                {
                    await LogAttemptAsync(
                        provider.ProviderName,
                        provider.ModelName,
                        true,
                        result.Value.Telemetry.ResponseTimeMs,
                        null,
                        cancellationToken);

                    return result;
                }

                logger.LogWarning(
                    "AI provider {Provider} ({Model}) returned failure: {ErrorCode}",
                    provider.ProviderName,
                    provider.ModelName,
                    result.Error.Code);

                await LogAttemptAsync(
                    provider.ProviderName,
                    provider.ModelName,
                    false,
                    (int)stopwatch.ElapsedMilliseconds,
                    result.Error.Description,
                    cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                stopwatch.Stop();
                logger.LogWarning(
                    "AI provider {Provider} ({Model}) timed out after {Timeout}s.",
                    provider.ProviderName,
                    provider.ModelName,
                    timeoutSeconds);

                await LogAttemptAsync(
                    provider.ProviderName,
                    provider.ModelName,
                    false,
                    (int)stopwatch.ElapsedMilliseconds,
                    AiErrors.ProviderTimeout.Description,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogWarning(
                    ex,
                    "AI provider {Provider} ({Model}) threw an exception.",
                    provider.ProviderName,
                    provider.ModelName);

                await LogAttemptAsync(
                    provider.ProviderName,
                    provider.ModelName,
                    false,
                    (int)stopwatch.ElapsedMilliseconds,
                    ex.Message,
                    cancellationToken);
            }
        }

        return Result.Failure<AiGenerationResult>(AiErrors.AllProvidersFailed);
    }

    private async Task LogAttemptAsync(
        string providerName,
        string modelName,
        bool isSuccess,
        int responseTimeMs,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var truncatedError = errorMessage is { Length: > MaxErrorLength }
            ? errorMessage[..MaxErrorLength]
            : errorMessage;

        var logResult = AiProviderLog.Create(
            providerName,
            modelName,
            isSuccess,
            Math.Max(0, responseTimeMs),
            truncatedError);

        if (logResult.IsSuccess)
        {
            dbContext.AiProviderLogs.Add(logResult.Value);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
