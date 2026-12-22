using AutoMapper;
using MultiShop.Cargo.Dto.Dtos.CargoCompanyDtos;
using MultiShop.Cargo.Dto.Dtos.CargoCustomerDtos;
using MultiShop.Cargo.Entity.Concrete;

namespace MultiShop.Cargo.Business.Mappings;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<CargoCompany, CreateCargoCompanyDto>().ReverseMap();
        CreateMap<CargoCompany, UpdateCargoCompanyDto>().ReverseMap();
        CreateMap<CargoCompany, ResultCargoCompanyDto>().ReverseMap();

        CreateMap<CargoCustomer, CreateCargoCustomerDto>().ReverseMap();
        CreateMap<CargoCustomer, UpdateCargoCustomerDto>().ReverseMap();
        CreateMap<CargoCustomer, ResultCargoCustomerDto>().ReverseMap();
    }
}
