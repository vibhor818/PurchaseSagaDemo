
using System;
using Microsoft.EntityFrameworkCore;
namespace OrderApi;
public class Order
{
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
}
public class ProcessedMessage
{
    public int Id { get; set; }
    public string MessageKey { get; set; } = null!;
    public DateTime ProcessedAt { get; set; }
}
public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> opt) : base(opt) {}
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();
}
