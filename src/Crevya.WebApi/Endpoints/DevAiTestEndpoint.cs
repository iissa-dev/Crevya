namespace Crevya.WebApi.Endpoints;

public static class DevAiTestEndpoint
{
    public sealed record DevAiTestRequest(
        string BrandName = "Crevya Coffee",
        string BrandDescription = "Specialty coffee shop in Amman offering freshly roasted beans and iced drinks.",
        string TargetAudience = "University students and young professionals in Jordan",
        ContentType ContentType = ContentType.AdPost,
        IReadOnlyList<SocialPlatform>? Platforms = null,
        ContentLength ContentLength = ContentLength.Short,
        ToneOfVoice ToneOfVoice = ToneOfVoice.Casual,
        ContentLanguage ContentLanguage = ContentLanguage.JordanianArabic,
        string UserPrompt = "Write an ad for our new 20% off Iced Spanish Latte summer offer",
        bool GenerateImages = true);

    public static void MapDevAiTestEndpoints(this IEndpointRouteBuilder route)
    {
        var group = route.MapGroup("/api/dev").WithTags("Dev AI Test");

        group.MapPost("/ai-test", TestAiGenerationAsync)
            .Produces<ApiResponse<AiGenerationResult>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static async Task<IResult> TestAiGenerationAsync(
        DevAiTestRequest request,
        IPromptBuilder promptBuilder,
        IAiProviderOrchestrator orchestrator,
        CancellationToken cancellationToken)
    {
        var platforms = request.Platforms is { Count: > 0 }
            ? request.Platforms
            : [SocialPlatform.Instagram, SocialPlatform.X];

        var context = new PromptContext(
            Brand: new BrandProfile(request.BrandName, request.BrandDescription, request.TargetAudience),
            ContentType: request.ContentType,
            Platforms: platforms,
            ContentLength: request.ContentLength,
            ToneOfVoice: request.ToneOfVoice,
            ContentLanguage: request.ContentLanguage,
            UserPrompt: request.UserPrompt,
            HasImage: false,
            GenerateImages: request.GenerateImages);

        var promptRequest = promptBuilder.BuildGenerationPrompt(context);
        var result = await orchestrator.GenerateWithFallbackAsync(promptRequest, cancellationToken);

        return result.IsSuccess
            ? result.ToApiResponse()
            : result.ToProblem();
    }
}
