using MediatR;

namespace MultiShop.Order.Application.Features.Mediator.Commands.OrderingCommands
{
    public record RemoveOrderingCommand(int OrderingId) : IRequest;
}
