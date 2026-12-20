using AutoMapper;
using MediatR;
using MultiShop.Order.Application.Features.Mediator.Queries.OrderingQueries;
using MultiShop.Order.Application.Features.Mediator.Results.OrderingResults;
using MultiShop.Order.Application.Interfaces;
using MultiShop.Order.Domain.Entities;

namespace MultiShop.Order.Application.Features.Mediator.Handlers.OrderingHandlers;

public class GetOrderingQueryHandler(IRepository<Ordering> _repository, IMapper _mapper) : IRequestHandler<GetOrderingQuery, List<GetOrderingQueryResult>>
{
    public async Task<List<GetOrderingQueryResult>> Handle(GetOrderingQuery request, CancellationToken cancellationToken)
    {
        var orderings = await _repository.GetAllAsync();
        var mappedOrderings = _mapper.Map<List<GetOrderingQueryResult>>(orderings);
        return mappedOrderings;
    }
}
