namespace Crevya.Application.Common.Interfaces;

public interface IUser
{
    Guid Id { get; }
    string? UserName { get; }
    string? Email { get; }
}
