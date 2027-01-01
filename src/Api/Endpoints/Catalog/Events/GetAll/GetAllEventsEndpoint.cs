using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Events.GetAll;

public sealed class GetAllEventsEndpoint(IEventReader reader, IValidator<GetAllEventsQuery> validator) : Endpoint<GetAllEventsRequest>
{
    public override void Configure()
    {
        Get("/api/events");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAllEventsRequest request, CancellationToken ct)
    {
        var query = new GetAllEventsQuery(request.PageNumber, request.PageSize, request.Title, request.SortDescending,
            request.StartDate, request.VenueId, request.Status);

        var handler = new GetAllEventsQueryHandler(reader, validator);

        var result = await handler.HandleAsync(query, ct);
        if (result.IsFailure)
        {
            var status = result.Error!.Type switch
            {
                ErrorType.NotFound => 404,
                ErrorType.Conflict => 409,
                _ => 400
            };
            AddError(result.Error.Message);
            await Send.ErrorsAsync(status, ct);
            return;
        }

        await Send.OkAsync(result.Value, ct);
    }
}
