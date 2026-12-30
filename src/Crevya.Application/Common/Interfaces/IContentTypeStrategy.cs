namespace Crevya.Application.Common.Interfaces;

public interface IContentTypeStrategy
{
    ContentType Type { get; }
    string BuildInstructions(PromptContext context);
}
