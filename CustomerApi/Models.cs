
using Microsoft.EntityFrameworkCore;
namespace CustomerApi;
public class Customer
{
    public System.Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Balance { get; set; }
}
public class ProcessedMessage
{
    public int Id { get; set; }
    public string MessageKey { get; set; } = null!;
    public System.DateTime ProcessedAt { get; set; }
}
public class CustomerDbContext : DbContext
{
    public CustomerDbContext(DbContextOptions<CustomerDbContext> opt) : base(opt) {}
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();
}
