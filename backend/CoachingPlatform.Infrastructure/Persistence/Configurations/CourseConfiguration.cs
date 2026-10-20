using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Infrastructure.Persistence.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachingPlatform.Infrastructure.Persistence.Configurations;

internal sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");
        builder.HasKey(c => c.Id);

        builder.Property<Guid>("TenantIdValue").HasColumnName("TenantId").IsRequired();
        builder.Property(c => c.Title).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(4000);
        builder.Property(c => c.ThumbnailUrl).HasMaxLength(500);
        builder.Property(c => c.IsPublished).HasDefaultValue(false);
        builder.Property(c => c.IsDeleted).HasDefaultValue(false);

        builder.OwnsOne(c => c.Price, b => b.ConfigureMoney("Price_Amount", "Price_Currency"));

        builder.HasIndex("TenantIdValue");
    }
}
