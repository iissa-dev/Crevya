namespace Crevya.Domain.Common.Errors;

public static class AiProviderLogErrors
{
    public static readonly Error EmptyProviderName =
        new("AiProviderLog.EmptyProviderName", "Provider name cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyModelName =
        new("AiProviderLog.EmptyModelName", "Model name cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidResponseTime =
        new("AiProviderLog.InvalidResponseTime", "Response time cannot be negative.", ErrorType.Validation);
}

