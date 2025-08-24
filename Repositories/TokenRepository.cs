using FacilityLeasing.Data.Context;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Repositories.Interfaces;

namespace FacilityLeasing.Repositories;

public class TokenRepository(BaseContext _context) : GenericRepository<Token>(_context), ITokenRepository
{ }
