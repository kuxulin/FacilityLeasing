namespace FacilityLeasing.Repositories.Interfaces;

public interface IGenericRepository<TEntity>
{
    IQueryable<TEntity> GetAll();
    Task AddAsync(TEntity entity);
}
