using Domain.Entities;

namespace Business.Abstract.Repositories;

public interface IEntityRepository<T> where T : class, IEntity, new()
{
    Task CreateAsync(T entity);
    Task<T> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
}