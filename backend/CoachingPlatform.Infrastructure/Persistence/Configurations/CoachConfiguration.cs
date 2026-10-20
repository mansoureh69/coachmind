using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.Enums;
using CoachingPlatform.Infrastructure.Persistence.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachingPlatform.Infrastructure.Persistence.Configurations;

internal sealed class CoachConfiguration : IEntityTypeConfiguration<Coach>
{
    public void Configure(EntityTypeBuilder<Coach> builder)
    {
        builder.ToTable("Coaches");
        builder.HasKey(c => c.Id);

        // Subdomain (Slug value object) — unique across the platform
        builder.OwnsOne(c => c.Subdomain, b =>
        {
            b.Property(s => s.Value)
                .HasColumnName("Subdomain")
                .HasMaxLength(63)
                .IsRequired();
            b.HasIndex(s => s.Value).IsUnique();
        });

        // Email value object
        builder.OwnsOne(c => c.Email, b => b.ConfigureEmail());

        builder.Property(c => c.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Bio).HasMaxLength(2000);
        builder.Property(c => c.AvatarUrl).HasMaxLength(500);
        builder.Property(c => c.StripeAccountId).HasMaxLength(100);

        builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(CoachStatus.Pending);

        builder.Property(c => c.Plan)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(c => c.IsDeleted).HasDefaultValue(false);
        builder.Property(c => c.DeletedAtUtc);
    }
}
