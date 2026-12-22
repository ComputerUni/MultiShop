namespace MultiShop.Cargo.DataAccess.Abstract.UnitOfWork;

public interface IUnitOfWork
{
    Task<bool> SaveChangesAsync();
}
