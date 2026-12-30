namespace Crevya.Application.Ai.Strategies;

public sealed class ArticleToPostStrategy : IContentTypeStrategy
{
    public ContentType Type => ContentType.ArticleToPost;

    public string BuildInstructions(PromptContext context) =>
        """
        Content Type: Article-to-Post Repurposing.
        Transform the user's article or long-form text into engaging, high-impact social post copy (or a concise numbered thread when suited to X).
        Extract only the strongest takeaways, keep it easy to scan, preserve accuracy, and end with an engaging closing CTA or question.
        """;
}
