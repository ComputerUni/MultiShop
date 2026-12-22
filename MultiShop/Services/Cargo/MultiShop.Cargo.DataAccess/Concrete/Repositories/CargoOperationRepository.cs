using MultiShop.Cargo.DataAccess.Abstract.Repositories;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.DataAccess.Concrete.Repositories;

public class CargoOperationRepository(CargoContext context) : GenericRepository<CargoOperation>(context), ICargoOperationRepository
{
}
