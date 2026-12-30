namespace Crevya.Domain.Entities;

public class GeneratedImage : BaseEntity
{
    public Guid ChatSessionId { get; private set; }

    public ChatSession? ChatSession { get; private set; }

    public Guid BatchId { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    public string PromptUsed { get; private set; } = string.Empty;

    public string AspectRatio { get; private set; } = string.Empty;

    public string ProviderUsed { get; private set; } = string.Empty;

    private GeneratedImage() { }

    public static Result<GeneratedImage> Create(
        Guid chatSessionId,
        Guid batchId,
        string imageUrl,
        string promptUsed,
        string aspectRatio,
        string providerUsed)
    {
        if (chatSessionId == Guid.Empty)
            return Result.Failure<GeneratedImage>(GeneratedImageErrors.InvalidChatSessionId);

        if (batchId == Guid.Empty)
            return Result.Failure<GeneratedImage>(GeneratedImageErrors.InvalidBatchId);

        if (string.IsNullOrWhiteSpace(imageUrl))
            return Result.Failure<GeneratedImage>(GeneratedImageErrors.EmptyImageUrl);

        if (string.IsNullOrWhiteSpace(promptUsed))
            return Result.Failure<GeneratedImage>(GeneratedImageErrors.EmptyPromptUsed);

        if (string.IsNullOrWhiteSpace(aspectRatio))
            return Result.Failure<GeneratedImage>(GeneratedImageErrors.EmptyAspectRatio);

        if (string.IsNullOrWhiteSpace(providerUsed))
            return Result.Failure<GeneratedImage>(GeneratedImageErrors.EmptyProviderUsed);

        var image = new GeneratedImage
        {
            ChatSessionId = chatSessionId,
            BatchId = batchId,
            ImageUrl = imageUrl.Trim(),
            PromptUsed = promptUsed.Trim(),
            AspectRatio = aspectRatio.Trim(),
            ProviderUsed = providerUsed.Trim()
        };

        return Result.Success(image);
    }
}

