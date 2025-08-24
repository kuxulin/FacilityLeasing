using FacilityLeasing.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacilityLeasing.Data.Configurations;

public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.HasKey(f => f.Code);

        builder
            .HasMany(f => f.PlacementContracts)
            .WithOne(c => c.Facility)
            .HasForeignKey(c => c.FacilityCode);

        builder.HasIndex(f => f.Code);
    }
}
