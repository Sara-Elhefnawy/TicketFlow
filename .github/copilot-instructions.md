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
- Don't register handlers (Wolverine arrives with the API layer).
- For queries, adding one registration line in Add<Module>Module and one error to an existing
  error catalog is allowed. Say which files you edited. Anything else existing: ask first.
- Tests follow the integration test rules above. Also cover: filters combine, paging and total
  count, ordering tie-break, and the ownership NotFound.
