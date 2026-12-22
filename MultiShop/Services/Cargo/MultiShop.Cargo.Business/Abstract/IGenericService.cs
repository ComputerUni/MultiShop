using MultiShop.Cargo.Business.Results;
using MultiShop.Cargo.Entity.Abstract;

namespace MultiShop.Cargo.Business.Abstract;

public interface IGenericService<TEntity> where TEntity : BaseEntity
{
    Task<BaseResult<List<TEntity>>> GetAllAsync();
    IQueryable<BaseResult<TEntity>> GetQueryable();
    Task<BaseResult<TEntity>> GetByIdAsync(int id);
    Task<BaseResult<object>> CreateAsync(TEntity entity);
    Task<BaseResult<object>> UpdateAsync(TEntity entity);
    Task<BaseResult<object>> DeleteAsync(int id);
}
