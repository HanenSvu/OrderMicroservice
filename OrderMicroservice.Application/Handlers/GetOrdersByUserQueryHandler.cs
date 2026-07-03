using MediatR;
using Microsoft.Extensions.Logging;
using OrderMicroservice.Application.DTOs;
using OrderMicroservice.Application.Queries;
using OrderMicroservice.Domain.Interfaces;

namespace OrderMicroservice.Application.Handlers
{
    public class GetOrdersByUserQueryHandler : IRequestHandler<GetOrdersByUserQuery, List<OrderDto>>
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ILogger<GetOrdersByUserQueryHandler> _logger;

        public GetOrdersByUserQueryHandler(
            IOrderRepository orderRepo,
            ILogger<GetOrdersByUserQueryHandler> logger)
        {
            _orderRepo = orderRepo;
            _logger = logger;
        }

        public async Task<List<OrderDto>> Handle(GetOrdersByUserQuery request, CancellationToken cancellationToken)
        {
            // 1. جلب الطلبات من قاعدة البيانات
            var orders = await _orderRepo.GetByCustomerIdAsync(request.CustomerId);
            
            // 2. تحويل الكيانات إلى DTOs
            var orderDtos = orders.Select(order => new OrderDto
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
            }).ToList();

            _logger.LogInformation("Retrieved {Count} orders for customer {CustomerId}", orderDtos.Count, request.CustomerId);
            return orderDtos;
        }
    }
}