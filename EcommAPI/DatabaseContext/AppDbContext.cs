using EcommAPI.Models;
using Microsoft.EntityFrameworkCore;
using Order = EcommAPI.Models.Order;

namespace EcommAPI.DatabaseContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> users => Set<User>();
        public DbSet<Order> orders => Set<Order>();
        public DbSet<OrderItem> orderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Products> products => Set<Products>();
        public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Order>()
             .Property(o => o.RowVersion)
             .IsRowVersion();

            modelBuilder.Entity<Payment>()
            .Property(p => p.RowVersion)
            .IsRowVersion();

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.PaymentReference)
                .IsUnique();

            modelBuilder.Entity<IdempotencyKey>()
                .HasIndex(i => i.IdempotencyKeyValue)
                .IsUnique();
            modelBuilder.Entity<OrderItem>()
        .Property(o => o.TotalPrice)
        .HasComputedColumnSql("[Quantity] * [UnitPrice]")
        .ValueGeneratedOnAddOrUpdate();

        }
    }
}
