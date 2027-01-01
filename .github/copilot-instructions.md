# Application layer rules
- .NET modular monolith, DDD, WolverineFx (not MediatR).
- Follow the structure and naming of the Ordering application project.
- Commands only unless I ask for queries.
- No repositories. Handlers use the module's DbContext interface
  (DbSet<T> properties + SaveChangesAsync).
- Every command has a FluentValidation validator and a handler.
- Use the existing Result pattern and error catalogs.
- Business rules belong in the Domain. Handlers call domain methods.
- Comments explain why, not what.
- If a rule or domain method is missing, ask me. Don't invent it.

# Integration test rules
- Test through the application handlers against the real test database, not the domain directly.
- Follow the structure, base class, fixtures and naming of the existing Ordering integration test project and its CreateOrder test.
- Assert persisted state in the DB, not only result.IsSuccess.
- Cover the happy path and every failure path a handler can return.
- Never modify existing files. Only add new test files. If an existing file needs a change, stop and ask me.
- Don't invent domain methods, handlers or rules. If something is missing, ask me.
- Name tests Method_Scenario_ExpectedResult. Comments explain why the scenario matters.
- Before writing code, list the planned test cases and wait for my confirmation.

# Query (read-side) rules
- Only when I ask for a query. Copy the structure and naming of my existing queries:
  Catalog GetAllEvents, GetEventById, ListVenues, Reservations GetUnavailableSeats.
- Queries do NOT use the DbContext interface in handlers. The handler calls a reader interface
  that lives in Application/Abstractions. Its EF implementation lives in Infrastructure/Readers
  and uses the module's own DbContext. Register it AddScoped in the module's Add<Module>Module.
- Reader: AsNoTracking, project straight into the DTO with Select. Never put a domain entity or
  value object in a DTO. No N+1 (join or subquery in the same query). Paged queries need a
  deterministic order with Id as tie-breaker, and the total counted with the same filters before
  Skip/Take.
- Handler returns Result<T>. The reader returns plain data or null, and the handler turns null
  into NotFound from the module's error catalog. Paged results reuse the SharedKernel PagedResult
  record inside Result<T>.
- "My" queries (take a UserId): filter by UserId inside the query. A missing record and someone
  else's record return the same NotFound, so we never reveal that the id exists.
- Never read another module's tables or DbContext.
- Validator rules need .WithMessage() and .WithErrorCode().
- Don't register handlers. Wolverine isn't wired up yet; endpoints construct them.
- For queries, adding one registration line in Add<Module>Module and one error to an existing
  error catalog is allowed. Say which files you edited. Anything else existing: ask first.
- Tests follow the integration test rules above. Also cover: filters combine, paging and total
  count, ordering tie-break, and the ownership NotFound.

# API endpoint rules
## Scope
- Endpoints only expose commands and queries that already have a handler. If one is missing, ask me.
- Add new files under the API project's Endpoints folder. The only other changes allowed are
  the ones under "Validators" below. If anything else needs a change, stop and ask me.
- Work on one module at a time. First list each endpoint (verb, route, request, response, status
  codes) and wait for my confirmation.
- System actions get no public endpoint: MarkPaid and Expire. Ask me before exposing
  Complete or CreateReservationSeat.

## Validators
- Every command, and every query that takes input, has a FluentValidation validator. Its
  handler runs it, and its endpoint injects IValidator<T> and passes it to the handler.
- If a validator is missing, create it next to the command or query, and update that handler
  to validate first, the same way CreateEventCommandHandler does.
- Every rule has .WithMessage() and .WithErrorCode(). Only validate input shape (required,
  length, range, format). Business rules stay in the Domain. If a limit is unclear, ask me.
- Check that the module's Add<Module>Module registers validators. Add the registration if missing.
- A query with no input needs no validator.

## Structure
- FastEndpoints, one endpoint per use case.
- Folder and namespace: TicketFlow.Api.Endpoints.<Module>.<Entity>.<Action>
- Files: <Action><Entity>Endpoint.cs and <Action><Entity>Request.cs, both sealed
  (the request is a record). Copy the naming of the Catalog Events endpoints.
- Always use a Request record. Never bind a command or query directly from HTTP.
- Declare the response type: Endpoint<TRequest, TResponse>.

## HandleAsync
- Only: map request to command/query, call the handler, map the result to HTTP.
  No business logic, no validation, no DbContext queries.
- Inject the handler's dependencies (DbContext interface or reader, plus IValidator<T>) and
  construct the handler with new. Call the method name the handler really has
  (Handle or HandleAsync).
- Pass the CancellationToken through.
- Don't apply defaults in the endpoint. Pass nullable values as they are; the query owns defaults.

## Routes and binding
- Lowercase plural nouns, no verbs: /api/events, /api/events/{Id}, /api/events/{EventId}/prices
- GET reads, POST creates, PUT replaces or sets a value, DELETE removes. For a state change
  that fits none of these (cancel, confirm), use POST /api/<entity>/{Id}/<action>.
- GET filters are nullable properties marked [property: QueryParam].

## Responses
- Success: 200 with the value, 201 for a create, 204 when there is nothing to return.
  Never echo the command or request back.
- Failure: choose the status from result.Error.Type, never a fixed code. Read the ErrorType enum
  first: validation = 400, not found = 404, conflict = 409. For any other value, ask me.
- Add the error with AddError(result.Error!.Message), then Send.ErrorsAsync(status, ct).

## Security
- Authentication isn't set up yet, so use AllowAnonymous().
- Never take UserId from the body, route or query string. If a command or query needs a
  UserId, stop and ask me where it comes from.

## Done
- The solution builds. Show me the list of files you added and edited.
