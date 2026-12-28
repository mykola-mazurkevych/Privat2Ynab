using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Privat2Ynab.Domain.Plans;

namespace Privat2Ynab.Infrastructure.Persistence.Configurations;

internal sealed class PlanConfiguration :
    IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable(nameof(Privat2YnabDbContext.Plans));
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Property(p => p.YnabId).IsRequired();
        builder.Property(p => p.Name).IsRequired().HasConversion<string>();
        builder.Property(p => p.IsDefault).HasDefaultValue(false);
        builder.HasIndex(p => p.IsDefault).IsUnique().HasFilter("IsDefault = 1");
        builder.Property(p => p.Token).IsRequired();
    }
}