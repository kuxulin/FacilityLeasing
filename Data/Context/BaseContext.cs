using FacilityLeasing.Data.Configurations;
using FacilityLeasing.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FacilityLeasing.Data.Context;

public class BaseContext(DbContextOptions<BaseContext> options) : DbContext(options)
{
    public DbSet<Facility> Facilities { get; set; }
    public DbSet<ProcessEquipment> Equipments { get; set; }
    public DbSet<PlacementContract> Contracts { get; set; }
    public DbSet<Token> Tokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new EquipmentConfiguration());
        builder.ApplyConfiguration(new FacilityConfiguration());
    }
}
