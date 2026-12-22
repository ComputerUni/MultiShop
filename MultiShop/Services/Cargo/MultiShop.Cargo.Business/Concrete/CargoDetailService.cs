using MultiShop.Cargo.Business.Abstract;
using MultiShop.Cargo.Business.Results;
using MultiShop.Cargo.DataAccess.Abstract.Repositories;
using MultiShop.Cargo.DataAccess.Abstract.UnitOfWork;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.Business.Concrete;

public class CargoDetailService(ICargoDetailRepository _repository, IUnitOfWork _unitOfWork) : ICargoDetailService
{
    public async Task<BaseResult<object>> CreateAsync(CargoDetail entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if(value is null)
        {
            return BaseResult<object>.NotFound("Kargo detayı bulunamadı.");
        }
        _repository.Delete(value);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo detayı başarıyla silindi.");
    }

    public async Task<BaseResult<List<CargoDetail>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<CargoDetail>>.Success(values);
    }

    public async Task<BaseResult<CargoDetail>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        return BaseResult<CargoDetail>.Success(value);
    }

    public IQueryable<BaseResult<CargoDetail>> GetQueryable()
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResult<object>> UpdateAsync(CargoDetail entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo detayı başarıyla güncellendi.");
    }
}
