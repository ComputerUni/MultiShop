using MultiShop.Cargo.DataAccess.Abstract.UnitOfWork;

namespace MultiShop.Cargo.DataAccess.Concrete.UnitOfWork;

public class UnitOfWork(CargoContext _context) : IUnitOfWork
{
    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
