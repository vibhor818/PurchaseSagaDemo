
using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
namespace CustomerApi;
public class ReserveCustomerFundsConsumer : IConsumer<ReserveCustomerFunds>
{
    private readonly CustomerDbContext _db;
    public ReserveCustomerFundsConsumer(CustomerDbContext db) => _db = db;

    public async Task Consume(ConsumeContext<ReserveCustomerFunds> context)
    {
        var msg = context.Message;
        var key = $"{msg.OrderId}:ReserveCustomerFunds";
        if (await _db.ProcessedMessages.AnyAsync(m => m.MessageKey == key)) return;

        var customer = await _db.Customers.FindAsync(msg.CustomerId);
        _db.ProcessedMessages.Add(new ProcessedMessage { MessageKey = key, ProcessedAt = System.DateTime.UtcNow });

        if (customer == null)
        {
            await _db.SaveChangesAsync();
            await context.Publish(new CustomerFundsReservationFailed(msg.OrderId, 
                msg.CustomerId, "Customer not found"));
            return;
        }

        if (customer.Balance >= msg.Amount)
        {
            customer.Balance -= msg.Amount;
            await _db.SaveChangesAsync();
            await context.Publish(new CustomerFundsReserved(msg.OrderId, msg.CustomerId, msg.Amount));
        }
        else
        {
            await _db.SaveChangesAsync();
            await context.Publish(new CustomerFundsReservationFailed(msg.OrderId, msg.CustomerId, "Insufficient funds"));
        }
    }
}

public class RefundCustomerConsumer : IConsumer<RefundCustomer>
{
    private readonly CustomerDbContext _db;
    public RefundCustomerConsumer(CustomerDbContext db) => _db = db;
    public async Task Consume(ConsumeContext<RefundCustomer> context)
    {
        var msg = context.Message;
        var key = $"{msg.OrderId}:RefundCustomer";
        if (await _db.ProcessedMessages.AnyAsync(m => m.MessageKey == key)) return;

        var customer = await _db.Customers.FindAsync(msg.CustomerId);
        if (customer != null) customer.Balance += msg.Amount;

        _db.ProcessedMessages.Add(new ProcessedMessage { MessageKey = key, ProcessedAt = System.DateTime.UtcNow });
        await _db.SaveChangesAsync();
    }
}
