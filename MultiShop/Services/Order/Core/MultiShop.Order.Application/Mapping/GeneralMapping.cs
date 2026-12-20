using AutoMapper;
using MultiShop.Order.Application.Features.Mediator.Commands.OrderingCommands;
using MultiShop.Order.Application.Features.Mediator.Results.OrderingResults;
using MultiShop.Order.Domain.Entities;

namespace MultiShop.Order.Application.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<Ordering, CreateOrderingCommand>().ReverseMap();
        CreateMap<Ordering, UpdateOrderingCommand>().ReverseMap();
        CreateMap<Ordering, RemoveOrderingCommand>().ReverseMap();
        CreateMap<Ordering, GetOrderingQueryResult>().ReverseMap();
        CreateMap<Ordering, GetOrderingByIdQueryResult>().ReverseMap();
    }
}
