using FastEndpoints;
using FluentValidation;
using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.Catalog.Application.Features.Events.Query.GetById;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Api.Endpoints.Catalog.Events.GetById;

public sealed class GetEventByIdEndpoint(IEventReader reader, IValidator<GetEventByIdQuery> validator) : Endpoint<GetEventByIdRequest, GetAllEventsQueryDTO>
{
    public override void Configure()
    {
        Get("/api/events/{Id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetEventByIdRequest request, CancellationToken ct)
    {
        var handler = new GetEventByIdQueryHandler(reader, validator);

        var result = await handler.Handle(new GetEventByIdQuery(request.Id), ct);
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

        await Send.OkAsync(result.Value!, ct);
    }
}
