namespace Crevya.Domain.Common.Errors;

public static class ContentGenerationErrors
{
    public static readonly Error InvalidChatSessionId =
        new("ContentGeneration.InvalidChatSessionId", "Chat session id cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidBatchId =
        new("ContentGeneration.InvalidBatchId", "Batch id cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidOptions =
        new("ContentGeneration.InvalidOptions", "Generation options cannot be null.", ErrorType.Validation);

    public static readonly Error InvalidTelemetry =
        new("ContentGeneration.InvalidTelemetry", "AI telemetry cannot be null.", ErrorType.Validation);

    public static readonly Error EmptyUserPrompt =
        new("ContentGeneration.EmptyUserPrompt", "User prompt cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyGeneratedText =
        new("ContentGeneration.EmptyGeneratedText", "Generated text cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyProviderUsed =
        new("ContentGeneration.EmptyProviderUsed", "Provider name cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyModelUsed =
        new("ContentGeneration.EmptyModelUsed", "Model name cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidResponseTime =
        new("ContentGeneration.InvalidResponseTime", "Response time cannot be negative.", ErrorType.Validation);

    public static readonly Error InvalidRating =
        new("ContentGeneration.InvalidRating", "Invalid generation rating value.", ErrorType.Validation);

    public static readonly Error NotFound =
        new("ContentGeneration.NotFound", "Content generation was not found.", ErrorType.NotFound);
}

