using MultiShop.Cargo.Business.Abstract;
using MultiShop.Cargo.Business.Results;
using MultiShop.Cargo.DataAccess.Abstract.Repositories;
using MultiShop.Cargo.DataAccess.Abstract.UnitOfWork;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.Business.Concrete;

public class CargoOperationService(ICargoOperationRepository _repository, IUnitOfWork _unitOfWork) : ICargoOperationService
{
    public async Task<BaseResult<object>> CreateAsync(CargoOperation entity)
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
            return BaseResult<object>.NotFound("Kargo hareketi bulunamadı.");
        }
        _repository.Delete(value);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo hareketi başarıyla silindi.");
    }

    public async Task<BaseResult<List<CargoOperation>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<CargoOperation>>.Success(values);
    }

    public async Task<BaseResult<CargoOperation>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        return BaseResult<CargoOperation>.Success(value);
    }

    public IQueryable<BaseResult<CargoOperation>> GetQueryable()
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResult<object>> UpdateAsync(CargoOperation entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo hareketi başarıyla güncellendi.");
    }
}
