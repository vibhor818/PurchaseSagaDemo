
using Contracts;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace OrderApi.Controllers;
[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _db;
    private readonly ISendEndpointProvider _sendEndpointProvider;
    public OrdersController(OrderDbContext db, ISendEndpointProvider sendEndpointProvider)
    {
        _db = db;
        _sendEndpointProvider = sendEndpointProvider;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var order = new Order { Id = System.Guid.NewGuid(), CustomerId = dto.CustomerId, Amount = dto.Amount, Status = "Pending", CreatedAt = System.DateTime.UtcNow };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        var endpoint = await _sendEndpointProvider.GetSendEndpoint(new System.Uri("queue:purchase-saga"));
        await endpoint.Send(new StartPurchase(order.Id, order.CustomerId, order.Amount));

        return Accepted(new { order.Id });
    }
}

public record CreateOrderDto(System.Guid CustomerId, decimal Amount);
