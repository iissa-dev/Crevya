namespace Crevya.Application.Features.Authentication.Commands.Register;

public sealed record RegisterCommand(
    [Required]
    string UserName,
     [Required]
     [EmailAddress]
    string Email,
     [Required]
     [MinLength(6, ErrorMessage = "Password must be at least 6 digit")]
    string Password
) : IRequest<Result<Guid>>;

