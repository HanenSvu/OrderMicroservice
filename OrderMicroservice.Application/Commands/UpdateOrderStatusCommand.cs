using MediatR;

namespace OrderMicroservice.Application.Commands
{
    public record UpdateOrderStatusCommand(
        Guid OrderId,
        string Status
    ) : IRequest<bool>;
}