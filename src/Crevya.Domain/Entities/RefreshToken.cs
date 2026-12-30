namespace Crevya.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public bool IsRevoked => RevokedAt is not null;
    public bool IsExpired => ExpiresAt <= DateTime.UtcNow;

    private RefreshToken() { }

    public void Revoke()
    {
        if (IsRevoked) return;

        RevokedAt = DateTime.UtcNow;
    }

    public static Result<RefreshToken> Create(Guid userId, string tokenHash, DateTime expiresAt)
    {
        if (userId == Guid.Empty)
            return Result.Failure<RefreshToken>(new Error("InvalidUserId", "User id cannot be empty.", ErrorType.Validation));

        if (string.IsNullOrWhiteSpace(tokenHash))
            return Result.Failure<RefreshToken>(new Error("InvlaidToken", "Refresh Token Cannot be empty.", ErrorType.Validation));

        if (expiresAt <= DateTime.UtcNow)
            return Result.Failure<RefreshToken>(new Error("Expire", "Refresh Token Expire", ErrorType.Validation));

        var token = new RefreshToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt
        };

        return Result.Success(token);
    }
}

