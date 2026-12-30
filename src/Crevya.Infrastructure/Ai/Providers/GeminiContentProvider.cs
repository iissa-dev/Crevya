namespace Crevya.Infrastructure.Ai.Providers;

public sealed class GeminiContentProvider(
    Client? client,
    GeminiModelOptions modelOptions) : IAiContentProvider
{
    private static readonly CreateInteractionOptions NoRetryOptions = new()
    {
        RetryConfig = new RetryConfig(
            strategy: RetryConfig.RetryStrategy.NONE,
            retryConnectionErrors: false)
    };

    public string ProviderName => "Gemini";
    public string ModelName => modelOptions.ModelName;
    public int Priority => modelOptions.Priority;
    public bool IsEnabled =>
        client is not null &&
        modelOptions.Enabled &&
        !string.IsNullOrWhiteSpace(modelOptions.ModelName);
    public bool SupportsVision => modelOptions.SupportsVision;

    public async Task<Result<AiGenerationResult>> GenerateAsync(
        AiPromptRequest request,
        CancellationToken cancellationToken = default)
    {
        if (client is null)
            return Result.Failure<AiGenerationResult>(AiErrors.NoAvailableProvider);

        var stopwatch = Stopwatch.StartNew();

        var interactionRequest = BuildInteraction(request);
        var response = await client.Interactions.CreateAsync(
            interactionRequest,
            NoRetryOptions,
            cancellationToken);

        var text = response.Interaction?.OutputText;
        stopwatch.Stop();

        if (string.IsNullOrWhiteSpace(text))
            return Result.Failure<AiGenerationResult>(AiErrors.EmptyResponse);

        var telemetry = new AiTelemetry(ProviderName, ModelName, (int)stopwatch.ElapsedMilliseconds);
        return Result.Success(new AiGenerationResult(text, telemetry));
    }

    private CreateModelInteraction BuildInteraction(AiPromptRequest request)
    {
        var input = request.HasImage
            ? InteractionsInput.CreateArrayOfContent(
            [
                Content.CreateText(new TextContent { Text = request.UserPrompt }),
                Content.CreateImage(new ImageContent
                {
                    Data = Convert.ToBase64String(request.ImageBytes!),
                    MimeType = MapImageMimeType(request.ImageMimeType)
                })
            ])
            : InteractionsInput.CreateStr(request.UserPrompt);

        return new CreateModelInteraction
        {
            Model = ModelName,
            Input = input,
            SystemInstruction = string.IsNullOrWhiteSpace(request.SystemPrompt)
                ? null
                : request.SystemPrompt,
            ResponseFormat = request.ExpectJson
                ? new TextResponseFormat { MimeType = "application/json" }
                : null,
            Store = false
        };
    }

    private static ImageContentMimeType MapImageMimeType(string? mimeType) =>
        mimeType?.Trim().ToLowerInvariant() switch
        {
            "image/png" => ImageContentMimeType.ImagePng,
            "image/webp" => ImageContentMimeType.ImageWebp,
            "image/gif" => ImageContentMimeType.ImageGif,
            "image/heic" => ImageContentMimeType.ImageHeic,
            "image/heif" => ImageContentMimeType.ImageHeif,
            _ => ImageContentMimeType.ImageJpeg
        };
}
