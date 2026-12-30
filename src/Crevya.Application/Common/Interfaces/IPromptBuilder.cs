namespace Crevya.Application.Common.Interfaces;

public interface IPromptBuilder
{
    AiPromptRequest BuildGenerationPrompt(
        PromptContext context,
        byte[]? imageBytes = null,
        string? imageMimeType = null);

    AiPromptRequest BuildRefinementPrompt(RefinementPromptContext context);
}
