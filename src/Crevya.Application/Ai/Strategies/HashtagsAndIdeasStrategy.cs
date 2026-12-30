namespace Crevya.Application.Ai.Strategies;

public sealed class HashtagsAndIdeasStrategy : IContentTypeStrategy
{
    public ContentType Type => ContentType.HashtagsAndIdeas;

    public string BuildInstructions(PromptContext context) =>
        """
        Content Type: Campaign Ideas & Hashtags.
        Provide:
        1. Actionable, creative post/campaign ideas tailored specifically to the brand and target audience.
        2. Categorized hashtag sets (Broad, Niche, and Local/Regional).
        Keep ideas practical, varied, and ready to execute on each selected platform.
        """;
}
