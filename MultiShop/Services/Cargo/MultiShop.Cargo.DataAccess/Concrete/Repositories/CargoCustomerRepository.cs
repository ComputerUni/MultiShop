using MultiShop.Cargo.DataAccess.Abstract.Repositories;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.DataAccess.Concrete.Repositories;

public class CargoCustomerRepository(CargoContext context) : GenericRepository<CargoCustomer>(context), ICargoCustomerRepository
{
}
