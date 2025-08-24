using FacilityLeasing.Data.Context;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Repositories.Interfaces;

namespace FacilityLeasing.Repositories;

public class FacilityRepository(BaseContext _context) : GenericRepository<Facility>(_context), IFacilityRepository
{
}
