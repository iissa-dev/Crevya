using System.Security.Claims;
using Crevya.Application.Common.Interfaces;
using Crevya.Application.Features.Authentication.Dtos;
using Crevya.Domain.Common;
using Crevya.Domain.Entities;
using MediatR;

namespace Crevya.Application.Features.Authentication.Commands.Login;

public sealed class LoginCommandHandler(IIdentityService identityService, IJwtService jwtService, IHashService hashService, IApplicationDbContext dbContext) : IRequestHandler<LoginCommand, Result<TokenDto>>
{
    public async Task<Result<TokenDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var userResult = await identityService.ValidateCredentialsAsync(request.UserNameOrEmail, request.Password, cancellationToken);

        if (userResult.IsFailure)
            return Result.Failure<TokenDto>(userResult.Error);

        var user = userResult.Value;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? ""),
            new(ClaimTypes.Email, user.Email ?? ""),
        };

        // Todo: fetch user roles and add it to claim

        var accessToken = jwtService.GenerateAccessToken(claims);
        var refreshToken = jwtService.GenerateRefreshToken();

        var tokenResult = RefreshToken.Create(user.Id, hashService.Hash(refreshToken), DateTime.UtcNow.AddDays(7));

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
            CurrentUser = new CurrentUserDto(user.Id, user.UserName ?? "", user.Email ?? "", "", []), // Todo: Add role and roles
        });
    }
}