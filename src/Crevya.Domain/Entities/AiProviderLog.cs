namespace Crevya.Domain.Entities;

public class AiProviderLog : BaseEntity
{
    public string ProviderName { get; private set; } = string.Empty;

    public string ModelName { get; private set; } = string.Empty;

    public bool IsSuccess { get; private set; }

    public int ResponseTimeMs { get; private set; }

    public string? ErrorMessage { get; private set; }

    private AiProviderLog() { }

    public static Result<AiProviderLog> Create(
        string providerName,
        string modelName,
        bool isSuccess,
        int responseTimeMs,
        string? errorMessage = null)
    {
        if (string.IsNullOrWhiteSpace(providerName))
            return Result.Failure<AiProviderLog>(AiProviderLogErrors.EmptyProviderName);

        if (string.IsNullOrWhiteSpace(modelName))
            return Result.Failure<AiProviderLog>(AiProviderLogErrors.EmptyModelName);

        if (responseTimeMs < 0)
            return Result.Failure<AiProviderLog>(AiProviderLogErrors.InvalidResponseTime);

        var log = new AiProviderLog
        {
            ProviderName = providerName.Trim(),
            ModelName = modelName.Trim(),
            IsSuccess = isSuccess,
            ResponseTimeMs = responseTimeMs,
            ErrorMessage = string.IsNullOrWhiteSpace(errorMessage) ? null : errorMessage.Trim()
        };

        return Result.Success(log);
    }
}

