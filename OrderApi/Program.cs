
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderApi;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<OrderDbContext>(opt => opt.UseSqlite("Data Source=order.db"));
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ConfirmOrderConsumer>();
    x.AddConsumer<CancelOrderConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => { h.Username("guest"); h.Password("guest"); });
        cfg.ReceiveEndpoint("order-service", e =>
        {
            e.ConfigureConsumer<ConfirmOrderConsumer>(context);
            e.ConfigureConsumer<CancelOrderConsumer>(context);
        });
    });
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    db.Database.EnsureCreated();
}
app.MapControllers();
app.Run();
