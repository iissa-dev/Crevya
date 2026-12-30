namespace Crevya.Domain.Common.Errors;

public static class AuthErrors
{
    public static readonly Error UserNotFound =
        new("Auth.UserNotFound", "User was not found.", ErrorType.NotFound);
}

