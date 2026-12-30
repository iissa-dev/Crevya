namespace Crevya.Application.Features.Authentication.Commands.Logout;

public sealed record LogoutCommand([Required] string RefreshToken) : IRequest<Result>;

