using Microsoft.EntityFrameworkCore;
using MultiShop.Cargo.DataAccess.Abstract;
using MultiShop.Cargo.Entity.Abstract;

namespace MultiShop.Cargo.DataAccess.Concrete.Repositories;

public class GenericRepository<TEntity>(CargoContext _context) : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly DbSet<TEntity> _table = _context.Set<TEntity>();

    public async Task CreateAsync(TEntity entity)
    {
        await _table.AddAsync(entity);
    }

    public void Delete(TEntity entity)
    {
        _table.Remove(entity);
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        return await _table.AsNoTracking().ToListAsync();
    }

    public async Task<TEntity> GetByIdAsync(int id)
    {
        return await _table.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public IQueryable<TEntity> GetQueryable()
    {
        return _table;
    }

    public void Update(TEntity entity)
    {
        _table.Update(entity);
    }
}
