using MediatR;
using Microsoft.Extensions.Logging;
using OrderMicroservice.Application.DTOs;
using OrderMicroservice.Application.Queries;
using OrderMicroservice.Domain.Interfaces;

namespace OrderMicroservice.Application.Handlers
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ILogger<GetOrderByIdQueryHandler> _logger;

        public GetOrderByIdQueryHandler(
            IOrderRepository orderRepo,
            ILogger<GetOrderByIdQueryHandler> logger)
        {
            _orderRepo = orderRepo;
            _logger = logger;
        }

        public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            // 1. جلب الطلب من قاعدة البيانات
            var order = await _orderRepo.GetByIdAsync(request.Id);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found", request.Id);
                return null;
            }

            // 2. تحويل الكيان إلى DTO
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                ShippingAddress = order.ShippingAddress,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };
        }
    }
}