using MediatR;
using OrderMicroservice.Application.DTOs;

namespace OrderMicroservice.Application.Commands
{
    public record CreateOrderCommand(
        Guid CustomerId,
        string ShippingAddress,
        List<OrderItemDto> Items
    ) : IRequest<OrderDto>;
}
