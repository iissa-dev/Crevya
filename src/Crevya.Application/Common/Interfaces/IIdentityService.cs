namespace Crevya.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<Result<Guid>> CreateUserAsync(string username, string email, string password, CancellationToken cancellationToken = default);
    Task<Result<IUser>> ValidateCredentialsAsync(string userNameOrEmail, string password, CancellationToken cancellationToken = default);
    Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
    Task<Result<IUser>> GetUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);
}