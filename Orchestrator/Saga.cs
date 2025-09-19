
using Contracts;
using MassTransit;
using System.Collections.Concurrent;
namespace Orchestrator;
public class PurchaseSagaState
{
    public System.Guid OrderId { get; set; }
    public System.Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Started";
}
public static class SagaStore
{
    public static ConcurrentDictionary<System.Guid, PurchaseSagaState> Sagas { get; } = new();
}
public class StartPurchaseConsumer : IConsumer<StartPurchase>
{
    public async Task Consume(ConsumeContext<StartPurchase> context)
    {
        var m = context.Message;
        SagaStore.Sagas[m.OrderId] = new PurchaseSagaState { OrderId = m.OrderId, CustomerId = m.CustomerId, Amount = m.Amount, Status = "WaitingForReserve" };
        var endpoint = await context.GetSendEndpoint(new System.Uri("queue:customer-service"));
        await endpoint.Send(new ReserveCustomerFunds(m.OrderId, m.CustomerId, m.Amount));
    }
}

public class CustomerFundsReservedConsumer : IConsumer<CustomerFundsReserved>
{
    public async Task Consume(ConsumeContext<CustomerFundsReserved> context)
    {
        if (!SagaStore.Sagas.TryRemove(context.Message.OrderId, out var saga)) return;
        var endpoint = await context.GetSendEndpoint(new System.Uri("queue:order-service"));
        await endpoint.Send(new ConfirmOrder(context.Message.OrderId));
    }
}

public class CustomerFundsFailedConsumer : IConsumer<CustomerFundsReservationFailed>
{
    public async Task Consume(ConsumeContext<CustomerFundsReservationFailed> context)
    {
        if (!SagaStore.Sagas.TryRemove(context.Message.OrderId, out var saga)) return;
        var endpoint = await context.GetSendEndpoint(new System.Uri("queue:order-service"));
        await endpoint.Send(new CancelOrder(context.Message.OrderId, context.Message.Reason));
    }
}
