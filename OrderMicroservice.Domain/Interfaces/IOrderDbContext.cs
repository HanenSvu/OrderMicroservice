using OrderMicroservice.Domain.Entities;

namespace OrderMicroservice.Domain.Interfaces
{
    public interface IOrderDbContext
    {
        // استخدام IQueryable بدلاً من DbSet لتجنب الاعتماد على EF
        IQueryable<Order> Orders { get; }
        IQueryable<OrderItem> OrderItems { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
