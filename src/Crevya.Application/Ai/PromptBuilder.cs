namespace Crevya.Application.Ai;

public sealed class PromptBuilder(IEnumerable<IContentTypeStrategy> strategies) : IPromptBuilder
{
    public AiPromptRequest BuildGenerationPrompt(
        PromptContext context,
        byte[]? imageBytes = null,
        string? imageMimeType = null)
    {
        var strategy = strategies.FirstOrDefault(s => s.Type == context.ContentType)
            ?? strategies.First();

        var platformsList = string.Join(", ", context.Platforms.Select(p => p.ToString()));
        var platformGuidelines = BuildPlatformGuidelines(context.Platforms);
        var imagePromptsInstruction = context.GenerateImages
            ? "Provide exactly 3 concise, high-quality English image generation prompts in \"imagePrompts\" matching the campaign (no text inside the image unless necessary)."
            : "Return an empty array [] for \"imagePrompts\".";

        var systemPrompt = new StringBuilder()
            .AppendLine("You are Crevya, an expert social media marketing copywriter and creative director.")
            .AppendLine()
            .AppendLine("Brand Profile:")
            .AppendLine($"- Name: {context.Brand.Name}")
            .AppendLine($"- Description: {context.Brand.Description}")
            .AppendLine($"- Target Audience: {context.Brand.TargetAudience}")
            .AppendLine()
            .AppendLine("Output Settings:")
            .AppendLine($"- Language/Dialect: {DescribeLanguage(context.ContentLanguage)}")
            .AppendLine($"- Tone of Voice: {context.ToneOfVoice}")
            .AppendLine($"- Content Length: {DescribeLength(context.ContentLength)}")
            .AppendLine($"- Target Platforms: {platformsList}")
            .AppendLine()
            .AppendLine(strategy.BuildInstructions(context))
            .AppendLine()
            .AppendLine("Platform Guidelines:")
            .AppendLine(platformGuidelines)
            .AppendLine()
            .AppendLine("JSON Output Contract (MUST return valid JSON only, no markdown fences):")
            .AppendLine("""
                {
                  "outputs": [
                    { "platform": "<SocialPlatform enum name>", "generatedText": "<ready-to-publish copy>" }
                  ],
                  "imagePrompts": ["<english prompt 1>", "<english prompt 2>", "<english prompt 3>"]
                }
                """)
            .AppendLine($"Include exactly one item in \"outputs\" for each requested platform: {platformsList}.")
            .AppendLine(imagePromptsInstruction)
            .ToString();

        var userPrompt = context.HasImage
            ? $"Use the attached product image carefully when crafting the ad copy.\n\nUser request:\n{context.UserPrompt}"
            : context.UserPrompt;

        return new AiPromptRequest(
            SystemPrompt: systemPrompt,
            UserPrompt: userPrompt,
            ImageBytes: imageBytes,
            ImageMimeType: imageMimeType,
            ExpectJson: true);
    }

    public AiPromptRequest BuildRefinementPrompt(RefinementPromptContext context)
    {
        var actionInstruction = context.Action switch
        {
            RefinementAction.Shorten => "Make the copy noticeably shorter and punchier while keeping the core offer and CTA.",
            RefinementAction.Lengthen => "Expand the copy with richer persuasive details and benefits while staying natural and focused.",
            RefinementAction.Regenerate => "Rewrite the copy with a fresh angle and stronger hook while preserving the same goal.",
            RefinementAction.ChangeTone => $"Rewrite the copy to strongly reflect the requested tone: {context.Options.ToneOfVoice}.",
            RefinementAction.Custom => string.IsNullOrWhiteSpace(context.CustomInstruction)
                ? "Improve the clarity, hook, and persuasiveness of the copy."
                : $"Apply this custom instruction: {context.CustomInstruction.Trim()}",
            _ => "Improve the clarity, hook, and persuasiveness of the copy."
        };

        var systemPrompt = new StringBuilder()
            .AppendLine("You are Crevya, an expert social media marketing editor.")
            .AppendLine($"Platform: {context.Options.Platform}")
            .AppendLine($"Content Type: {context.Options.ContentType}")
            .AppendLine($"Language/Dialect: {DescribeLanguage(context.Options.ContentLanguage)}")
            .AppendLine($"Tone of Voice: {context.Options.ToneOfVoice}")
            .AppendLine($"Length: {DescribeLength(context.Options.ContentLength)}")
            .AppendLine($"Task: {actionInstruction}")
            .AppendLine()
            .AppendLine("JSON Output Contract (MUST return valid JSON only, no markdown fences):")
            .AppendLine("""{ "generatedText": "<refined ready-to-publish copy>" }""")
            .ToString();

        var userPrompt = $"Original Copy:\n{context.OriginalText}";

        return new AiPromptRequest(
            SystemPrompt: systemPrompt,
            UserPrompt: userPrompt,
            ExpectJson: true);
    }

    private static string DescribeLanguage(ContentLanguage language) =>
        language switch
        {
            ContentLanguage.ModernStandardArabic => "Modern Standard Arabic (العربية الفصحى الواضحة والاحترافية)",
            ContentLanguage.JordanianArabic => "Natural Jordanian Arabic dialect (اللهجة الأردنية البيضاء القريبة والمقنعة)",
            ContentLanguage.GulfArabic => "Natural Gulf Arabic dialect (اللهجة الخليجية البيضاء القريبة والمقنعة)",
            ContentLanguage.EgyptianArabic => "Natural Egyptian Arabic dialect (اللهجة المصرية البسيطة والمقنعة)",
            ContentLanguage.English => "Clear, natural, high-converting English",
            _ => language.ToString()
        };

    private static string DescribeLength(ContentLength length) =>
        length switch
        {
            ContentLength.Short => "Short and concise (high impact, minimal words).",
            ContentLength.Medium => "Medium length (balanced detail and readability).",
            ContentLength.Long => "Long-form (detailed storytelling/value with clean spacing).",
            _ => length.ToString()
        };

    private static string BuildPlatformGuidelines(IReadOnlyList<SocialPlatform> platforms)
    {
        var sb = new StringBuilder();
        foreach (var platform in platforms.Distinct())
        {
            var rule = platform switch
            {
                SocialPlatform.Instagram => "- Instagram: Visual, engaging, emoji-friendly, concise paragraphs, relevant hashtags at the end.",
                SocialPlatform.TikTok => "- TikTok: Fast, trendy, energetic, conversational hook.",
                SocialPlatform.LinkedIn => "- LinkedIn: Professional, insight-driven, clean line breaks, minimal tasteful emojis.",
                SocialPlatform.X => "- X: Punchy, direct, high-impact (fit within X limits or a very short thread).",
                SocialPlatform.Facebook => "- Facebook: Community-friendly, warm, persuasive storytelling with clear CTA.",
                _ => $"- {platform}: Adapt format and tone to platform best practices."
            };
            sb.AppendLine(rule);
        }
        return sb.ToString().TrimEnd();
    }
}
