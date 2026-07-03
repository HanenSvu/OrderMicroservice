using Microsoft.EntityFrameworkCore;
using OrderMicroservice.Domain.Entities;
using OrderMicroservice.Domain.Interfaces;

namespace OrderMicroservice.Infrastructure.Data
{
    public class OrderDbContext : DbContext, IOrderDbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // تنفيذ واجهة IOrderDbContext
        IQueryable<Order> IOrderDbContext.Orders => Orders;
        IQueryable<OrderItem> IOrderDbContext.OrderItems => OrderItems;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasConversion<string>();

            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Order>(entity =>
           {
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
           });
           modelBuilder.Entity<OrderItem>(entity =>
          {
           entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
          });
        }
    }
}
