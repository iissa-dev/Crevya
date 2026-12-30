namespace Crevya.Application.Features.Authentication.Commands.Logout;

public sealed class LogoutCommandHandler(
    IHashService hashService,
    IApplicationDbContext db)
    : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = hashService.Hash(request.RefreshToken);

        var refreshToken = await db.RefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null)
        {
            return Result.Success();
        }

        if (refreshToken.RevokedAt is null)
        {
            refreshToken.Revoke();
            await db.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}