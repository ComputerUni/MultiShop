using MultiShop.Cargo.Business.Abstract;
using MultiShop.Cargo.Business.Results;
using MultiShop.Cargo.DataAccess.Abstract.Repositories;
using MultiShop.Cargo.DataAccess.Abstract.UnitOfWork;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.Business.Concrete;

public class CargoCompanyService(ICargoCompanyRepository _repository, IUnitOfWork _unitOfWork) : ICargoCompanyService
{
    public async Task<BaseResult<object>> CreateAsync(CargoCompany entity)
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
            return BaseResult<object>.NotFound("Kargo firması bulunamadı.");
        }
        _repository.Delete(value);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo firması başarıyla silindi.");
    }

    public async Task<BaseResult<List<CargoCompany>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<CargoCompany>>.Success(values);
    }

    public async Task<BaseResult<CargoCompany>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        return BaseResult<CargoCompany>.Success(value);
    }

    public IQueryable<BaseResult<CargoCompany>> GetQueryable()
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResult<object>> UpdateAsync(CargoCompany entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kargo firması başarıyla güncellendi.");
    }
}
