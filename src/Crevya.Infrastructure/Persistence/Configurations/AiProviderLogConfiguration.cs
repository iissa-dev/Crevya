namespace Crevya.Infrastructure.Persistence.Configurations;

public class AiProviderLogConfiguration : IEntityTypeConfiguration<AiProviderLog>
{
    public void Configure(EntityTypeBuilder<AiProviderLog> builder)
    {
        builder.ToTable("AiProviderLogs");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.ProviderName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.ModelName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(l => l.IsSuccess)
            .IsRequired();

        builder.Property(l => l.ResponseTimeMs)
            .IsRequired();

        builder.Property(l => l.ErrorMessage)
            .HasMaxLength(1000);

        builder.HasIndex(l => new { l.ProviderName, l.CreatedAt });
        builder.HasIndex(l => l.IsSuccess);
    }
}

