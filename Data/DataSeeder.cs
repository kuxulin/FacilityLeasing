using Bogus;
using FacilityLeasing.Data.Context;
using FacilityLeasing.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FacilityLeasing.Data;

public class DataSeeder(BaseContext _context)
{
    public async Task ExecuteAsync()
    {
        if (await _context.Facilities.AnyAsync())
            return;

        var facilitiesConfig = new Faker<Facility>()
            .RuleFor(f => f.Name, faker => faker.Company.CompanyName())
            .RuleFor(f => f.Area, faker => faker.Random.Double(20, 200));

        var equipmentsConfig = new Faker<ProcessEquipment>()
            .RuleFor(e => e.Area, f => f.Random.Double(5, 20))
            .RuleFor(e => e.Name, f => f.Commerce.ProductName());

        var facilities = facilitiesConfig.Generate(5);
        var equipments = equipmentsConfig.Generate(5);
        var contract = new PlacementContract()
        { Equipment = equipments[0], Facility = facilities[0], EquipmentsCount = 1 };

        await _context.Facilities.AddRangeAsync(facilities);
        await _context.Equipments.AddRangeAsync(equipments);
        await _context.Contracts.AddAsync(contract);

        await _context.Tokens.AddAsync(new Token
        {
            Content = "very secret content"
        });

        await _context.SaveChangesAsync();
    }
}
