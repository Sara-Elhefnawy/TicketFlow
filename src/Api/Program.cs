using TicketFlow.Catalog.Infrastructure.Persistence;
using TicketFlow.Ordering.Infrastructure.Persistence;
using TicketFlow.Reservations.Infrastructure.Persistence;
using TicketFlow.SharedKernel.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCatalogModule(builder.Configuration).AddOrderingModule(builder.Configuration).AddReservationModule(builder.Configuration).AddSharedKernelInfrastructure();

builder.Services.AddFastEndpoints();

var app = builder.Build();

app.MapFastEndpoints();

app.Run();
