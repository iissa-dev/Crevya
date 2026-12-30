namespace Crevya.Domain.Common.Errors;

public static class AiErrors
{
    public static readonly Error InvalidRequest =
        new("Ai.InvalidRequest", "AI prompt request cannot be empty.", ErrorType.Validation);

    public static readonly Error NoAvailableProvider =
        new("Ai.NoAvailableProvider", "No enabled AI provider is available.", ErrorType.InternalServerError);

    public static readonly Error NoVisionProvider =
        new("Ai.NoVisionProvider", "No enabled AI provider supports vision input.", ErrorType.InternalServerError);

    public static readonly Error AllProvidersFailed =
        new("Ai.AllProvidersFailed", "All AI providers failed to generate a response.", ErrorType.InternalServerError);

    public static readonly Error ProviderTimeout =
        new("Ai.ProviderTimeout", "The AI provider request timed out.", ErrorType.InternalServerError);

    public static readonly Error ProviderRequestFailed =
        new("Ai.ProviderRequestFailed", "The AI provider failed to process the request.", ErrorType.InternalServerError);

    public static readonly Error EmptyResponse =
        new("Ai.EmptyResponse", "The AI provider returned an empty response.", ErrorType.InternalServerError);

    public static readonly Error ImageProviderUnavailable =
        new("Ai.ImageProviderUnavailable", "No enabled AI image provider is available.", ErrorType.InternalServerError);
}
