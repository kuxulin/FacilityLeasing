using FacilityLeasing.Data.Context;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Repositories.Interfaces;

namespace FacilityLeasing.Repositories;

public class ContractRepository(BaseContext _context) : GenericRepository<PlacementContract>(_context), IContractRepository
{
}
