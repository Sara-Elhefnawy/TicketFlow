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
