
using MassTransit;
using Orchestrator;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<StartPurchaseConsumer>();
    x.AddConsumer<CustomerFundsReservedConsumer>();
    x.AddConsumer<CustomerFundsFailedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => { h.Username("guest"); h.Password("guest"); });
        cfg.ReceiveEndpoint("purchase-saga", e =>
        {
            e.ConfigureConsumer<StartPurchaseConsumer>(context);
            e.ConfigureConsumer<CustomerFundsReservedConsumer>(context);
            e.ConfigureConsumer<CustomerFundsFailedConsumer>(context);
        });
    });
});
var app = builder.Build();
app.Run();
