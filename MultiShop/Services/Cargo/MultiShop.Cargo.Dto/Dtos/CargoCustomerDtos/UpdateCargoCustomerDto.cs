using MultiShop.Cargo.Dto.Abstract;

namespace MultiShop.Cargo.Dto.Dtos.CargoCustomerDtos;

public class UpdateCargoCustomerDto : BaseDto
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string District { get; set; }
    public string City { get; set; }
    public string Address { get; set; }
}
