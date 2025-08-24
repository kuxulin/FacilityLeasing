using FacilityLeasing.Data.Context;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Repositories.Interfaces;

namespace FacilityLeasing.Repositories;

public class EquipmentRepository(BaseContext _context) : GenericRepository<ProcessEquipment>(_context), IEquipmentRepository
{
}
