# ADR-003: Migrations are an explicit step

- **Status:** Accepted
- **Date:** 2026-12-02

## Context

TicketFlow is a modular monolith. Catalog, Reservations and Ordering each have
their own DbContext and their own schema (`catalog`, `reservations`,
`ordering`) in one PostgreSQL database. Each module keeps its migration history
in its own `__EFMigrationsHistory` table inside its schema.

The Api may run as more than one instance, and the app's database user should
not need more rights than it uses to read and write data.

## Decision

The application never applies migrations. We do not call `Database.Migrate()`
at startup.

Instead:

- Each module has an `IDesignTimeDbContextFactory` so `dotnet ef` can build its
  context without starting the Api. The connection string comes from the
  `ConnectionStrings__DefaultConnection` environment variable.
- `scripts/migrate.ps1` applies the migrations of all three modules, in order,
  and stops at the first failure. It runs by hand, or as a deployment step.
- Seed data is not part of a migration. `TicketFlow.Seeder` calls each
  module's seeder, which checks for existing data first, so running it twice
  changes nothing. Only Catalog has seed data today.

## Reasons

- **No race on startup.** With several instances, each one would try to change
  the same schema at the same moment. A single explicit step runs once.
- **Least privilege.** The running app only needs to read and write data. The
  rights to change the schema stay with whoever runs the script.
- **A failed migration is not a failed deployment.** If startup applies
  migrations and one fails, the app does not start. With a separate step, the
  failure is visible, and the previous version of the app keeps running.
- **We see what runs, and when.** A person decides the moment and reads the
  output.
- **Seeding stays separate.** Migrations record the history of the schema.
  Demo data in them would run in every environment.

## Consequences

- Deployment gets a manual step. If someone forgets it, the app starts against
  an old schema and fails at the first query that needs the new column.
- Mitigation: run `migrate.ps1` in CI/CD before the new version starts. Later,
  add a health check that only reports pending migrations and never applies
  them.
- The options code for each DbContext exists in the factory and in the
  module's `AddXModule` method. They must stay the same, especially the
  history table name, or the tools and the app would use different tables.

## Alternatives considered

- **`Database.Migrate()` at startup.** Simple, and fine for a single-instance
  demo. Rejected because of the race, the permissions and the deployment
  coupling described above.
- **Idempotent SQL scripts (`dotnet ef migrations script --idempotent`).**
  A good option for production, because[Directory.Build.props](../../Directory.Build.props) a DBA can review the SQL. Not needed
  now. We can add it later without changing this decision, since it is still an
  explicit step.
- **Seeding at app startup in Development.** Convenient, but it blurs the
  line this ADR draws, and it needs guards to avoid duplicates.
