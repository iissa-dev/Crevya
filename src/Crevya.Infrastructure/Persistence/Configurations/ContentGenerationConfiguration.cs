namespace Crevya.Infrastructure.Persistence.Configurations;

public class ContentGenerationConfiguration : IEntityTypeConfiguration<ContentGeneration>
{
    public void Configure(EntityTypeBuilder<ContentGeneration> builder)
    {
        builder.ToTable("ContentGenerations");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.BatchId)
            .IsRequired();

        builder.Property(g => g.UserPrompt)
            .IsRequired();

        builder.Property(g => g.GeneratedText)
            .IsRequired();

        builder.Property(g => g.InputImageUrl)
            .HasMaxLength(500);

        builder.Property(g => g.ProviderUsed)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(g => g.ModelUsed)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(g => g.ResponseTimeMs)
            .IsRequired();

        builder.HasOne(g => g.ChatSession)
            .WithMany(c => c.Generations)
            .HasForeignKey(g => g.ChatSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(g => g.ParentGeneration)
            .WithMany()
            .HasForeignKey(g => g.ParentGenerationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(g => new { g.ChatSessionId, g.CreatedAt });
        builder.HasIndex(g => g.BatchId);
    }
}

