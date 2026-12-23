using Crevya.Domain.Entities;
using Crevya.Domain.Enums;
using Crevya.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Crevya.Infrastructure.Persistence.Configurations;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brand");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.Description)
            .IsRequired();

        builder.Property(b => b.TargetAudience)
            .IsRequired();

        builder.Property(b => b.ToneOfVoice)
            .HasDefaultValue(ToneOfVoice.Casual)
            .IsRequired(false);

        builder.Property(b => b.ContentLanguage)
            .HasDefaultValue(ContentLanguage.JordanianArabic)
            .IsRequired(false);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(b => new
        {
            b.UserId,
            b.CreatedAt
        });

        builder.HasIndex(b => b.UserId);
    }
}