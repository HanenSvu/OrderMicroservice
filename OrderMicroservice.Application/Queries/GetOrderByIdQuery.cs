using MediatR;
using OrderMicroservice.Application.DTOs;

namespace OrderMicroservice.Application.Queries
{
    public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto?>;
}
