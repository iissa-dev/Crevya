namespace Crevya.Domain.Common.Errors;

public static class ChatSessionErrors
{
    public static readonly Error InvalidUserId =
        new("ChatSession.InvalidUserId", "User id cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyTitle =
        new("ChatSession.EmptyTitle", "Chat session title cannot be empty.", ErrorType.Validation);

    public static readonly Error NotFound =
        new("ChatSession.NotFound", "Chat session was not found.", ErrorType.NotFound);
}

