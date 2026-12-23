using Crevya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
namespace Crevya.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DatabaseFacade Database { get; }

    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Brand> Brands { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
