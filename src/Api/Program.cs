using FastEndpoints;
using TicketFlow.Catalog.Infrastructure;
using TicketFlow.Ordering.Infrastructure;
using TicketFlow.Reservations.Infrastructure;
using TicketFlow.SharedKernel.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCatalogModule(builder.Configuration).AddOrderingModule(builder.Configuration).AddReservationModule(builder.Configuration).AddSharedKernelInfrastructure();

builder.Services.AddFastEndpoints();

var app = builder.Build();

app.MapFastEndpoints();

app.Run();
