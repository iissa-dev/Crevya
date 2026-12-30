namespace Crevya.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options), IApplicationDbContext
{
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public DbSet<Brand> Brands { get; set; }

    public DbSet<ChatSession> ChatSessions { get; set; }

    public DbSet<ContentGeneration> ContentGenerations { get; set; }

    public DbSet<GeneratedImage> GeneratedImages { get; set; }

    public DbSet<AiProviderLog> AiProviderLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}