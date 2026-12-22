using MultiShop.Cargo.Business.Abstract;
using MultiShop.Cargo.Business.Results;
using MultiShop.Cargo.DataAccess.Abstract.Repositories;
using MultiShop.Cargo.DataAccess.Abstract.UnitOfWork;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.Business.Concrete;

public class CargoCustomerService(ICargoCustomerRepository _repository, IUnitOfWork _unitOfWork) : ICargoCustomerService
{
    public async Task<BaseResult<object>> CreateAsync(CargoCustomer entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<object>.NotFound("Kargo müşterisi bulunamadı.");
        }
        _repository.Delete(value);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo müşterisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<CargoCustomer>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<CargoCustomer>>.Success(values);
    }

    public async Task<BaseResult<CargoCustomer>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        return BaseResult<CargoCustomer>.Success(value);
    }

    public IQueryable<BaseResult<CargoCustomer>> GetQueryable()
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResult<object>> UpdateAsync(CargoCustomer entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo müşterisi başarıyla güncellendi.");
    }
}
