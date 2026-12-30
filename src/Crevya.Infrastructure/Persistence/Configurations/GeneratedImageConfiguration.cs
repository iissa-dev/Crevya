namespace Crevya.Infrastructure.Persistence.Configurations;

public class GeneratedImageConfiguration : IEntityTypeConfiguration<GeneratedImage>
{
    public void Configure(EntityTypeBuilder<GeneratedImage> builder)
    {
        builder.ToTable("GeneratedImages");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.BatchId)
            .IsRequired();

        builder.Property(i => i.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(i => i.PromptUsed)
            .IsRequired();

        builder.Property(i => i.AspectRatio)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(i => i.ProviderUsed)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(i => i.ChatSession)
            .WithMany(c => c.GeneratedImages)
            .HasForeignKey(i => i.ChatSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => i.BatchId);
        builder.HasIndex(i => new { i.ChatSessionId, i.CreatedAt });
    }
}

