namespace Crevya.Application.Features.Authentication.Commands.Login;

public sealed class LoginCommandHandler(IIdentityService identityService, IJwtService jwtService, IHashService hashService, IApplicationDbContext dbContext) : IRequestHandler<LoginCommand, Result<TokenDto>>
{
    public async Task<Result<TokenDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var userResult = await identityService.ValidateCredentialsAsync(request.UserNameOrEmail, request.Password, cancellationToken);

        if (userResult.IsFailure)
            return Result.Failure<TokenDto>(userResult.Error);

        var user = userResult.Value;

        var rolesResult = await identityService.GetUserRolesAsync(user.Id, cancellationToken);

        if (rolesResult.IsFailure)
            return Result.Failure<TokenDto>(rolesResult.Error);

        var roles = rolesResult.Value;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? ""),
            new(ClaimTypes.Email, user.Email ?? ""),
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var accessToken = jwtService.GenerateAccessToken(claims);
        var refreshToken = jwtService.GenerateRefreshToken();

        var tokenResult = Domain.Entities.RefreshToken.Create(user.Id, hashService.Hash(refreshToken), DateTime.UtcNow.AddDays(7));

        if (tokenResult.IsFailure)
        {
            return Result.Failure<TokenDto>(tokenResult.Error);
        }

        var refreshTokenEntity = tokenResult.Value;

        dbContext.RefreshTokens.Add(refreshTokenEntity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new TokenDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshTokenEntity.ExpiresAt,
            CurrentUser = new CurrentUserDto(
                user.Id,
                user.UserName ?? "",
                user.Email ?? "",
                roles.FirstOrDefault() ?? "",
                roles),
        });
    }
}