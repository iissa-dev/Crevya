namespace Crevya.Application.Ai.Strategies;

public sealed class AdPostStrategy : IContentTypeStrategy
{
    public ContentType Type => ContentType.AdPost;

    public string BuildInstructions(PromptContext context) =>
        """
        Content Type: Promotional Ad Post.
        Structure each platform post with:
        1. A scroll-stopping opening hook tailored to the target audience.
        2. Concise, benefit-driven body copy highlighting why the brand/product matters.
        3. A clear, persuasive Call To Action (CTA).
        4. Relevant hashtags fitting the platform norms.
        Keep formatting clean and ready to publish directly.
        """;
}
