using MediatR;
using Microsoft.Extensions.Logging;
using OrderMicroservice.Application.Commands;
using OrderMicroservice.Domain.Enums;
using OrderMicroservice.Domain.Interfaces;

namespace OrderMicroservice.Application.Handlers
{
    public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, bool>
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ILogger<UpdateOrderStatusCommandHandler> _logger;

        public UpdateOrderStatusCommandHandler(
            IOrderRepository orderRepo,
            ILogger<UpdateOrderStatusCommandHandler> logger)
        {
            _orderRepo = orderRepo;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
        {
            // 1. جلب الطلب من قاعدة البيانات
            var order = await _orderRepo.GetByIdAsync(request.OrderId);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found", request.OrderId);
                return false;
            }

            // 2. تحويل الحالة من string إلى enum
            if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
            {
                _logger.LogWarning("Invalid status value: {Status}", request.Status);
                return false;
            }

            // 3. تحديث الحالة
            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;

            // 4. حفظ التغييرات
            await _orderRepo.UpdateAsync(order);
            _logger.LogInformation("Order {OrderId} status updated to {Status}", order.Id, newStatus);

            return true;
        }
    }
}