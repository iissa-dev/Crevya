namespace Crevya.Domain.Entities;

public class ChatSession : BaseEntity
{
    private readonly List<ContentGeneration> _generations = [];
    private readonly List<GeneratedImage> _generatedImages = [];

    public Guid UserId { get; private set; }

    public Guid? BrandId { get; private set; }

    public Brand? Brand { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public bool IsPinned { get; private set; }

    public bool IsFavorite { get; private set; }

    public IReadOnlyCollection<ContentGeneration> Generations => _generations.AsReadOnly();

    public IReadOnlyCollection<GeneratedImage> GeneratedImages => _generatedImages.AsReadOnly();

    private ChatSession() { }

    public static Result<ChatSession> Create(
        Guid userId,
        string title,
        Guid? brandId = null)
    {
        if (userId == Guid.Empty)
            return Result.Failure<ChatSession>(ChatSessionErrors.InvalidUserId);

        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure<ChatSession>(ChatSessionErrors.EmptyTitle);

        var session = new ChatSession
        {
            UserId = userId,
            BrandId = brandId,
            Title = title.Trim()
        };

        return Result.Success(session);
    }

    public void TogglePin()
    {
        IsPinned = !IsPinned;
    }

    public void ToggleFavorite()
    {
        IsFavorite = !IsFavorite;
    }

    public Result UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure(ChatSessionErrors.EmptyTitle);

        Title = title.Trim();
        return Result.Success();
    }
}

