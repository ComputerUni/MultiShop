using AutoMapper;
using MediatR;
using MultiShop.Order.Application.Features.Mediator.Commands.OrderingCommands;
using MultiShop.Order.Application.Interfaces;
using MultiShop.Order.Domain.Entities;

namespace MultiShop.Order.Application.Features.Mediator.Handlers.OrderingHandlers;

public class UpdateOrderingCommandHandler(IRepository<Ordering> _repository, IMapper _mapper) : IRequestHandler<UpdateOrderingCommand>
{
    public async Task Handle(UpdateOrderingCommand request, CancellationToken cancellationToken)
    {
        var ordering = await _repository.GetByIdAsync(request.OrderingId);
        _mapper.Map(request, ordering);
        await _repository.UpdateAsync(ordering);
    }
}
