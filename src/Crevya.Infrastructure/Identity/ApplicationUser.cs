using Crevya.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;
namespace Crevya.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>, IUser
{

}
