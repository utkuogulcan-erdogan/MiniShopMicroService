using Domain.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MiniShop.OrderService.Domain.Repositories;

namespace Infrastructure.Persistence.EntityFramework;

public class EfEntityRepositoryBase<TEntity,TDbContext>:IEntityRepository<TEntity> 
where TEntity : class, IEntity, new()
where TDbContext : DbContext
{
    protected readonly TDbContext _context;

    public EfEntityRepositoryBase(TDbContext context)
    {
        _context = context;
    }
    
    public async Task CreateAsync(TEntity entity)
    {
        await _context.Set<TEntity>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<TEntity> GetByIdAsync(Guid id)
    {
        return await _context.Set<TEntity>().FindAsync(id).AsTask();
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await Task.FromResult(_context.Set<TEntity>().AsEnumerable());
    }

    public async Task UpdateAsync(TEntity entity)
    {
         _context.Set<TEntity>().Update(entity);
         await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await _context.Set<TEntity>()
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync();
    }
}