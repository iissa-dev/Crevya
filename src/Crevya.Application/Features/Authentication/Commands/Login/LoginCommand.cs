using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Crevya.Application.Features.Authentication.Dtos;
using Crevya.Domain.Common;
using MediatR;

namespace Crevya.Application.Features.Authentication.Commands.Login;

public sealed class TokenDto
{
    public string AccessToken { get; set; } = string.Empty;
    [JsonIgnore]
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiresAt { get; set; }
    public CurrentUserDto? CurrentUser { get; set; }
}


public sealed record LoginCommand(
    [Required]
    string UserNameOrEmail,
    [Required]
    string Password
) : IRequest<Result<TokenDto>>;
