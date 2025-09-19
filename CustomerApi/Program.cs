
using MassTransit;
using Microsoft.EntityFrameworkCore;
using CustomerApi;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<CustomerDbContext>(opt => opt.UseSqlite("Data Source=customer.db"));
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ReserveCustomerFundsConsumer>();
    x.AddConsumer<RefundCustomerConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => { h.Username("guest"); h.Password("guest"); });
        cfg.ReceiveEndpoint("customer-service", e =>
        {
            e.ConfigureConsumer<ReserveCustomerFundsConsumer>(context);
            e.ConfigureConsumer<RefundCustomerConsumer>(context);
        });
    });
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();
    db.Database.EnsureCreated();
    if (!db.Customers.Any())
    {
        db.Customers.Add(new Customer { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Alice", Balance = 100m });
        db.Customers.Add(new Customer { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Bob", Balance = 20m });
        db.SaveChanges();
    }
}
app.MapControllers();
app.Run();
