using MediatR;
using MultiShop.Order.Application.Features.Mediator.Results.OrderingResults;

namespace MultiShop.Order.Application.Features.Mediator.Queries.OrderingQueries;

public record GetOrderingByIdQuery(int Id) : IRequest<GetOrderingByIdQueryResult>;
