namespace Crevya.Application.Features.Authentication.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<Result<TokenDto>>;

public sealed class RefreshTokenCommandHandler(
    IJwtService jwtService,
    IHashService hashService,
    IApplicationDbContext db,
    IIdentityService identityService
) : IRequestHandler<RefreshTokenCommand, Result<TokenDto>>
{
    public async Task<Result<TokenDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = hashService.Hash(request.RefreshToken);

        var refreshToken = await db.RefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null)
        {
            return Result.Failure<TokenDto>(new Error("InvalidRefreshToken", "Invalid or expired refresh token.", ErrorType.Unauthorized));
        }

        if (refreshToken.IsRevoked || refreshToken.IsExpired)
            return Result.Failure<TokenDto>(new Error("UnauthorizedError", "Token is expired or revoked.", ErrorType.Unauthorized));

        var userResult = await identityService.GetUserAsync(refreshToken.UserId, cancellationToken);

        if (userResult.IsFailure)
            return Result.Failure<TokenDto>(userResult.Error);

        var user = userResult.Value;

        var rolesResult = await identityService.GetUserRolesAsync(user.Id, cancellationToken);

        if (rolesResult.IsFailure)
            return Result.Failure<TokenDto>(rolesResult.Error);

        var roles = rolesResult.Value;

        var newRefreshToken = jwtService.GenerateRefreshToken();
        var tokenResult = Domain.Entities.RefreshToken.Create(
            user.Id,
            hashService.Hash(newRefreshToken),
            DateTime.UtcNow.AddDays(7));

        if (tokenResult.IsFailure)
            return Result.Failure<TokenDto>(tokenResult.Error);

        refreshToken.Revoke();
        db.RefreshTokens.Add(tokenResult.Value);
        await db.SaveChangesAsync(cancellationToken);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? ""),
            new(ClaimTypes.Email, user.Email ?? "")
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var accessToken = jwtService.GenerateAccessToken(claims);

        return Result.Success(new TokenDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            RefreshTokenExpiresAt = tokenResult.Value.ExpiresAt,
            CurrentUser = new CurrentUserDto(
                user.Id,
                user.UserName ?? "",
                user.Email ?? "",
                roles.FirstOrDefault() ?? "",
                roles)
        });
    }
}