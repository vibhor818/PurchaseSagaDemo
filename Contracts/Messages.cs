
namespace Contracts;
public record StartPurchase(System.Guid OrderId, System.Guid CustomerId, decimal Amount);
public record ReserveCustomerFunds(System.Guid OrderId, System.Guid CustomerId, decimal Amount);
public record CustomerFundsReserved(System.Guid OrderId, System.Guid CustomerId, decimal Amount);
public record CustomerFundsReservationFailed(System.Guid OrderId, System.Guid CustomerId, string Reason);
public record ConfirmOrder(System.Guid OrderId);
public record CancelOrder(System.Guid OrderId, string Reason);
public record RefundCustomer(System.Guid OrderId, System.Guid CustomerId, decimal Amount);
