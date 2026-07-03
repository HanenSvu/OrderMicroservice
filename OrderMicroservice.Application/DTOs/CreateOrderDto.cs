namespace OrderMicroservice.Application.DTOs
{
    public class CreateOrderDto
    {
        public Guid CustomerId { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
