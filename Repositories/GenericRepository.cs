using FacilityLeasing.Data.Context;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Repositories.Interfaces;

namespace FacilityLeasing.Repositories;

public class GenericRepository<TEntity>(BaseContext _context) : IGenericRepository<TEntity> where TEntity : class 
{
    public async Task AddAsync(TEntity entity)
    {
        await _context.Set<TEntity>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public IQueryable<TEntity> GetAll()
    {
        return _context.Set<TEntity>();
    }
}
