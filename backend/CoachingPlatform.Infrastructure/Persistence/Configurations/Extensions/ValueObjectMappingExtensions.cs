using CoachingPlatform.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachingPlatform.Infrastructure.Persistence.Configurations.Extensions;

public static class ValueObjectMappingExtensions
{
    /// <summary>Maps Money value object inline with Amount and Currency columns.</summary>
    public static void ConfigureMoney<TOwner>(
        this OwnedNavigationBuilder<TOwner, Money> builder,
        string amountColumnName,
        string? currencyColumnName = null) where TOwner : class
    {
        builder.Property(x => x.Amount)
            .HasColumnName(amountColumnName)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.Currency)
            .HasColumnName(currencyColumnName ?? $"{amountColumnName}_Currency")
            .HasMaxLength(3)
            .IsRequired();
    }

    /// <summary>Maps Email value object to a single column with optional unique index.</summary>
    public static void ConfigureEmail<TOwner>(
        this OwnedNavigationBuilder<TOwner, Email> builder,
        string columnName = "Email",
        bool isUnique = true) where TOwner : class
    {
        builder.Property(x => x.Value)
            .HasColumnName(columnName)
            .HasMaxLength(256)
            .IsRequired();

        if (isUnique)
            builder.HasIndex(x => x.Value).IsUnique();
    }
}
