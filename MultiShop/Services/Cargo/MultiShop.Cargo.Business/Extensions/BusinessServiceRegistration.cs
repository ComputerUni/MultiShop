using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MultiShop.Cargo.Business.Abstract;
using MultiShop.Cargo.Business.Concrete;
using System.Reflection;

namespace MultiShop.Cargo.Business.Extensions;

public static class BusinessServiceRegistration
{
    public static void AddBusinessServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<ICargoCompanyService, CargoCompanyService>();
        services.AddScoped<ICargoCustomerService, CargoCustomerService>();
        services.AddScoped<ICargoDetailService, CargoDetailService>();
        services.AddScoped<ICargoOperationService, CargoOperationService>();
    }
}
