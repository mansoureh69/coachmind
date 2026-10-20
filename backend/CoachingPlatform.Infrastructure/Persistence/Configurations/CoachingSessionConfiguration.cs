using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.Enums;
using CoachingPlatform.Infrastructure.Persistence.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachingPlatform.Infrastructure.Persistence.Configurations;

internal sealed class CoachingSessionConfiguration : IEntityTypeConfiguration<CoachingSession>
{
    public void Configure(EntityTypeBuilder<CoachingSession> builder)
    {
        builder.ToTable("CoachingSessions");
        builder.HasKey(s => s.Id);

        builder.Property<Guid>("TenantIdValue").HasColumnName("TenantId").IsRequired();
        builder.Property(s => s.CoachId).IsRequired();
        builder.Property(s => s.ClientId).IsRequired();
        builder.Property(s => s.ScheduledAt).IsRequired();
        builder.Property(s => s.DurationMinutes).IsRequired();
        builder.Property(s => s.MeetingUrl).HasMaxLength(500);
        builder.Property(s => s.GoogleCalendarEventId).HasMaxLength(200);

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(SessionStatus.Scheduled);

        // Optional price
        builder.OwnsOne(s => s.Price, b => b.ConfigureMoney("Price_Amount", "Price_Currency"));

        builder.HasIndex("TenantIdValue", "ScheduledAt");
    }
}
