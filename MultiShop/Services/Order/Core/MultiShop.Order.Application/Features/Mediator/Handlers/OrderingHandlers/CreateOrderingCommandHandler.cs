using AutoMapper;
using MediatR;
using MultiShop.Order.Application.Features.Mediator.Commands.OrderingCommands;
using MultiShop.Order.Application.Interfaces;
using MultiShop.Order.Domain.Entities;

namespace MultiShop.Order.Application.Features.Mediator.Handlers.OrderingHandlers;

public class CreateOrderingCommandHandler(IRepository<Ordering> _repository, IMapper _mapper) : IRequestHandler<CreateOrderingCommand>
{
    public async Task Handle(CreateOrderingCommand request, CancellationToken cancellationToken)
    {
        var ordering = _mapper.Map<Ordering>(request);
        await _repository.CreateAsync(ordering);
    }
}
