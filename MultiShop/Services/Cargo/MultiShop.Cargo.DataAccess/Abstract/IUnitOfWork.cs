namespace MultiShop.Cargo.DataAccess.Abstract;

public interface IUnitOfWork
{
    Task<bool> SaveChangesAsync();
}
