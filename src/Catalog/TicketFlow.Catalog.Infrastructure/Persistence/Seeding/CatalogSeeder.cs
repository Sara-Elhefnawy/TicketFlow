using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Catalog.Infrastructure.Persistence.Seeding;

public static class CatalogSeeder
{
    private const string VenueName = "Cairo Opera House";

    public static async Task SeedAsync(CatalogDbContext db, DateTime nowUtc, CancellationToken ct = default)
    {
        if (await db.Venues.AnyAsync(v => v.Name == VenueName, ct))
            return;

        var venue = Unwrap(Venue.Create(VenueName, "Cairo", "Gezira, Zamalek"));
        db.Venues.Add(venue);

        foreach (var row in new[] { "A", "B", "C", "D" })
        {
            var section = row is "A" or "B" ? "VIP" : "Standard";
            for (var number = 1; number <= 10; number++)
                db.Seats.Add(Unwrap(Seat.Create(venue.Id, new SeatNumber(row, number), section)));
        }

        var concert = Unwrap(Event.Create("Summer Concert", "An open-air night of live music.",
            venue.Id, nowUtc.AddDays(30), nowUtc));
        Check(concert.SetPrice("VIP", new Money(1500, "EGP")));
        Check(concert.SetPrice("Standard", new Money(600, "EGP")));
        Check(concert.Publish(nowUtc));

        var jazz = Unwrap(Event.Create("Jazz Night", "Live jazz quartet.",
            venue.Id, nowUtc.AddDays(45), nowUtc));
        Check(jazz.SetPrice("VIP", new Money(900, "EGP")));
        Check(jazz.SetPrice("Standard", new Money(400, "EGP")));
        Check(jazz.Publish(nowUtc));

        var comedy = Unwrap(Event.Create("Stand-up Comedy", "Draft event, no prices yet.",
            venue.Id, nowUtc.AddDays(60), nowUtc));

        db.Events.AddRange(concert, jazz, comedy);

        await db.SaveChangesAsync(ct);
    }

    private static T Unwrap<T>(Result<T> result) =>
        result.IsFailure ? throw new InvalidOperationException(result.Error?.Message) : result.Value;

    private static void Check(Result result)
    {
        if (result.IsFailure) throw new InvalidOperationException(result.Error?.Message);
    }
}
