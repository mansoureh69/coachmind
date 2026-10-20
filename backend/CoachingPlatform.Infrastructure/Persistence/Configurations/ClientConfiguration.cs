using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Infrastructure.Persistence.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachingPlatform.Infrastructure.Persistence.Configurations;

internal sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");
        builder.HasKey(c => c.Id);

        // TenantId stored as raw Guid column
        builder.Property<Guid>("TenantIdValue")
            .HasColumnName("TenantId")
            .IsRequired();

        builder.OwnsOne(c => c.Email, b => b.ConfigureEmail(isUnique: false));
        builder.Property(c => c.FullName).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Phone).HasMaxLength(30);
        builder.Property(c => c.Notes).HasMaxLength(2000);
        builder.Property(c => c.ClerkUserId).HasMaxLength(100);
        builder.Property(c => c.IsDeleted).HasDefaultValue(false);

        // Unique email per tenant
        builder.HasIndex("TenantIdValue", "Email").IsUnique();
    }
}
