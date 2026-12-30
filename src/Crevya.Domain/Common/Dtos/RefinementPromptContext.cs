namespace Crevya.Domain.Common.Dtos;

public sealed record RefinementPromptContext(
    string OriginalText,
    GenerationOptions Options,
    RefinementAction Action,
    string? CustomInstruction = null);
