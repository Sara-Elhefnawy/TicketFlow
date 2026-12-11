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
