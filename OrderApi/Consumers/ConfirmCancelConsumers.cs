
using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
namespace OrderApi;
public class ConfirmOrderConsumer : IConsumer<ConfirmOrder>
{
    private readonly OrderDbContext _db;
    public ConfirmOrderConsumer(OrderDbContext db) => _db = db;
    public async Task Consume(ConsumeContext<ConfirmOrder> context)
    {
        var key = $"{context.Message.OrderId}:ConfirmOrder";
        if (await _db.ProcessedMessages.AnyAsync(m => m.MessageKey == key)) return;
        var order = await _db.Orders.FindAsync(context.Message.OrderId);
        if (order != null) order.Status = "Confirmed";
        _db.ProcessedMessages.Add(new ProcessedMessage { MessageKey = key, ProcessedAt = System.DateTime.UtcNow });
        await _db.SaveChangesAsync();
    }
}

public class CancelOrderConsumer : IConsumer<CancelOrder>
{
    private readonly OrderDbContext _db;
    public CancelOrderConsumer(OrderDbContext db) => _db = db;
    public async Task Consume(ConsumeContext<CancelOrder> context)
    {
        var key = $"{context.Message.OrderId}:CancelOrder";
        if (await _db.ProcessedMessages.AnyAsync(m => m.MessageKey == key)) return;
        var order = await _db.Orders.FindAsync(context.Message.OrderId);
        if (order != null) order.Status = "Cancelled";
        _db.ProcessedMessages.Add(new ProcessedMessage { MessageKey = key, ProcessedAt = System.DateTime.UtcNow });
        await _db.SaveChangesAsync();
    }
}
