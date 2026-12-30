namespace Crevya.Infrastructure.Services;

public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
{
    public Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<Guid>> CreateUserAsync(string username, string email, string password, CancellationToken cancellationToken = default)
    {
        var exists = await userManager.FindByEmailAsync(email);

        if (exists is not null)
        {
            return Result.Failure<Guid>(new Error("duplicate", "Email Address already exists.", ErrorType.Conflict));
        }

        var user = new ApplicationUser
        {
            UserName = username,
            Email = email
        };

        var userResult = await userManager.CreateAsync(user, password);

        if (!userResult.Succeeded)
        {
            var error = userResult.Errors.FirstOrDefault();
            return Result.Failure<Guid>(new Error(error?.Code ?? "", error?.Description ?? "", ErrorType.InternalServerError));
        }

        var roleResult = await userManager.AddToRoleAsync(user, nameof(Role.User));

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            var error = userResult.Errors.FirstOrDefault();
            return Result.Failure<Guid>(new Error(error?.Code ?? "", error?.Description ?? "", ErrorType.InternalServerError));
        }

        return Result.Success(user.Id);
    }

    public async Task<Result<IUser>> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null) return Result.Failure<IUser>(new Error("User not found", "not found", ErrorType.NotFound));

        return Result.Success<IUser>(user);

    }

    public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return Result.Failure<IReadOnlyList<string>>(AuthErrors.UserNotFound);

        var roles = await userManager.GetRolesAsync(user);

        return Result.Success<IReadOnlyList<string>>(roles.ToList().AsReadOnly());
    }

    public async Task<Result<IUser>> ValidateCredentialsAsync(string userNameOrEmail, string password, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(userNameOrEmail);

        user ??= await userManager.FindByNameAsync(userNameOrEmail);

        if (user is null)
        {
            return Result.Failure<IUser>(
             new Error(
                 "InvalidCredentials",
                 "Invalid username/email or password.",
                 ErrorType.Validation));
        }

        var passwordValid = await userManager.CheckPasswordAsync(user, password);

        if (!passwordValid)
        {
            return Result.Failure<IUser>(
               new Error(
                   "InvalidCredentials",
                   "Invalid username/email or password.",
                   ErrorType.Validation));
        }

        return Result.Success<IUser>(user);
    }
}