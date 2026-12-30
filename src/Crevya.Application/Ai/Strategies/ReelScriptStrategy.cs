namespace Crevya.Application.Ai.Strategies;

public sealed class ReelScriptStrategy : IContentTypeStrategy
{
    public ContentType Type => ContentType.ReelScript;

    public string BuildInstructions(PromptContext context) =>
        """
        Content Type: Short-Form Video / Reel Script.
        Structure the script with clear timestamps:
        - [0-3s Hook]: Attention-grabbing opening line + visual cue.
        - [3-20s Value / Story]: Fast-paced spoken script with brief visual/on-screen text notes.
        - [Final CTA]: Strong closing action line.
        Keep spoken lines natural and punchy for the selected language/dialect.
        """;
}
