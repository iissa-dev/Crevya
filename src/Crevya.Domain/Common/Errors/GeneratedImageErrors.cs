namespace Crevya.Domain.Common.Errors;

public static class GeneratedImageErrors
{
    public static readonly Error InvalidChatSessionId =
        new("GeneratedImage.InvalidChatSessionId", "Chat session id cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidBatchId =
        new("GeneratedImage.InvalidBatchId", "Batch id cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyImageUrl =
        new("GeneratedImage.EmptyImageUrl", "Image url cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyPromptUsed =
        new("GeneratedImage.EmptyPromptUsed", "Image prompt cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyAspectRatio =
        new("GeneratedImage.EmptyAspectRatio", "Aspect ratio cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyProviderUsed =
        new("GeneratedImage.EmptyProviderUsed", "Provider name cannot be empty.", ErrorType.Validation);
}

