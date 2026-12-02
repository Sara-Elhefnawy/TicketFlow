using TicketFlow.Catalog.Infrastructure.Persistence;
using TicketFlow.Ordering.Infrastructure.Persistence;
using TicketFlow.Reservations.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCatalogModule(builder.Configuration).AddOrderingModule(builder.Configuration).AddReservationModule(builder.Configuration);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
