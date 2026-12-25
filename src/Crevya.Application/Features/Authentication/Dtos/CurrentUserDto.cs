namespace Crevya.Application.Features.Authentication.Dtos;

public sealed record CurrentUserDto(
    Guid UserId,
    string UserName,
    string Email,
    string Role,
    IReadOnlyList<string> Roles
);