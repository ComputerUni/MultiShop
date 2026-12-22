using MultiShop.Cargo.DataAccess.Abstract.Repositories;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.DataAccess.Concrete.Repositories;

public class CargoCompanyRepository(CargoContext context) : GenericRepository<CargoCompany>(context), ICargoCompanyRepository
{

}
