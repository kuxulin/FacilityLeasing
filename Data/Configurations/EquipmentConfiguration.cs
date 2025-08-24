using FacilityLeasing.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacilityLeasing.Data.Configurations;

public class EquipmentConfiguration : IEntityTypeConfiguration<ProcessEquipment>
{
    public void Configure(EntityTypeBuilder<ProcessEquipment> builder)
    {
        builder.HasKey(e => e.Code);

        builder
            .HasMany(e => e.PlacementContracts)
            .WithOne(c => c.Equipment)
            .HasForeignKey(c => c.EquipmentCode);
    }
}
