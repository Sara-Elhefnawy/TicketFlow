using FastEndpoints;
using FastEndpoints.OpenApi;
using Scalar.AspNetCore;
using TicketFlow.Catalog.Infrastructure;
using TicketFlow.Ordering.Infrastructure;
using TicketFlow.Reservations.Infrastructure;
using TicketFlow.SharedKernel.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCatalogModule(builder.Configuration).AddOrderingModule(builder.Configuration).AddReservationModule(builder.Configuration).AddSharedKernelInfrastructure();

builder.Services.AddFastEndpoints().OpenApiDocument();

var app = builder.Build();

app.UseFastEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();            // Serves /openapi/v1.json by default
    app.MapScalarApiReference(); // Reads /openapi/v1.json and serves UI at /scalar
}

app.Run();
