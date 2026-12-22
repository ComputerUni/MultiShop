using MultiShop.Cargo.DataAccess.Abstract;

namespace MultiShop.Cargo.DataAccess.Concrete;

public class UnitOfWork(CargoContext _context) : IUnitOfWork
{
    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
