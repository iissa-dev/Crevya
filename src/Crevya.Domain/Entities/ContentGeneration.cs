namespace Crevya.Domain.Entities;

public class ContentGeneration : BaseEntity
{
    public Guid ChatSessionId { get; private set; }

    public ChatSession? ChatSession { get; private set; }

    public Guid BatchId { get; private set; }

    public Guid? ParentGenerationId { get; private set; }

    public ContentGeneration? ParentGeneration { get; private set; }

    public ContentType ContentType { get; private set; }

    public SocialPlatform Platform { get; private set; }

    public ContentLength ContentLength { get; private set; }

    public ToneOfVoice ToneOfVoice { get; private set; }

    public ContentLanguage ContentLanguage { get; private set; }

    public RefinementAction? RefinementAction { get; private set; }

    public string UserPrompt { get; private set; } = string.Empty;

    public string? InputImageUrl { get; private set; }

    public string GeneratedText { get; private set; } = string.Empty;

    public string? SuggestedImagePrompt { get; private set; }

    public string ProviderUsed { get; private set; } = string.Empty;

    public string ModelUsed { get; private set; } = string.Empty;

    public int ResponseTimeMs { get; private set; }

    public GenerationRating? Rating { get; private set; }

    private ContentGeneration() { }

    public static Result<ContentGeneration> Create(
        Guid chatSessionId,
        Guid batchId,
        GenerationOptions options,
        string userPrompt,
        string generatedText,
        AiTelemetry telemetry,
        string? inputImageUrl = null,
        string? suggestedImagePrompt = null,
        Guid? parentGenerationId = null,
        RefinementAction? refinementAction = null)
    {
        if (chatSessionId == Guid.Empty)
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.InvalidChatSessionId);

        if (batchId == Guid.Empty)
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.InvalidBatchId);

        if (options is null)
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.InvalidOptions);

        if (telemetry is null)
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.InvalidTelemetry);

        if (string.IsNullOrWhiteSpace(userPrompt))
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.EmptyUserPrompt);

        if (string.IsNullOrWhiteSpace(generatedText))
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.EmptyGeneratedText);

        if (string.IsNullOrWhiteSpace(telemetry.ProviderUsed))
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.EmptyProviderUsed);

        if (string.IsNullOrWhiteSpace(telemetry.ModelUsed))
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.EmptyModelUsed);

        if (telemetry.ResponseTimeMs < 0)
            return Result.Failure<ContentGeneration>(ContentGenerationErrors.InvalidResponseTime);

        var generation = new ContentGeneration
        {
            ChatSessionId = chatSessionId,
            BatchId = batchId,
            ParentGenerationId = parentGenerationId,
            ContentType = options.ContentType,
            Platform = options.Platform,
            ContentLength = options.ContentLength,
            ToneOfVoice = options.ToneOfVoice,
            ContentLanguage = options.ContentLanguage,
            RefinementAction = refinementAction,
            UserPrompt = userPrompt.Trim(),
            InputImageUrl = string.IsNullOrWhiteSpace(inputImageUrl) ? null : inputImageUrl.Trim(),
            GeneratedText = generatedText.Trim(),
            SuggestedImagePrompt = string.IsNullOrWhiteSpace(suggestedImagePrompt) ? null : suggestedImagePrompt.Trim(),
            ProviderUsed = telemetry.ProviderUsed.Trim(),
            ModelUsed = telemetry.ModelUsed.Trim(),
            ResponseTimeMs = telemetry.ResponseTimeMs
        };

        return Result.Success(generation);
    }

    public Result Rate(GenerationRating rating)
    {
        if (!Enum.IsDefined(rating))
            return Result.Failure(ContentGenerationErrors.InvalidRating);

        Rating = rating;
        return Result.Success();
    }
}

