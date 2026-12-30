namespace Crevya.Application.Features.Authentication.Commands.Register;

public sealed class RegisterCommandHandler(IIdentityService identityService) : IRequestHandler<RegisterCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return await identityService.CreateUserAsync(
            request.UserName,
            request.Email,
            request.Password,
            cancellationToken);
    }
}