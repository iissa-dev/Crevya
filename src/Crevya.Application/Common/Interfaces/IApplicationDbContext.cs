namespace Crevya.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DatabaseFacade Database { get; }

    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Brand> Brands { get; }
    DbSet<ChatSession> ChatSessions { get; }
    DbSet<ContentGeneration> ContentGenerations { get; }
    DbSet<GeneratedImage> GeneratedImages { get; }
    DbSet<AiProviderLog> AiProviderLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

