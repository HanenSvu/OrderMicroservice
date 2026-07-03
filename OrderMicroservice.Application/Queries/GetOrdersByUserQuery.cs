using MediatR;
using OrderMicroservice.Application.DTOs;

namespace OrderMicroservice.Application.Queries
{
    public record GetOrdersByUserQuery(Guid CustomerId) : IRequest<List<OrderDto>>;
}
