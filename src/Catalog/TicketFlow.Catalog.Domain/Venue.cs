using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Domain;

public sealed class Venue : AggregateRoot<Guid>
{
    public const int NameMaxLength = 128;
    public const int CityMaxLength = 128;
    public const int AddressMaxLength = 128;

    public string Name { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public string Address { get; private set; } = default!;

    private Venue() {}

    public static Result<Venue> Create(string name, string city, string address)
    {
        if (string.IsNullOrWhiteSpace(name))
            return VenueErrors.InvalidName;
        if (name.Length > NameMaxLength)
            return VenueErrors.InvalidName;

        if (string.IsNullOrWhiteSpace(city))
            return VenueErrors.InvalidCity;
        if (city.Length > CityMaxLength)
            return VenueErrors.InvalidCity;

        if (string.IsNullOrWhiteSpace(address))
            return VenueErrors.InvalidAddress;
        if (address.Length > AddressMaxLength)
            return VenueErrors.InvalidAddress;

        var venue = new Venue
        {
            Id = Guid.NewGuid(),
            Name = name,
            City = city,
            Address = address
        };

        return venue;
    }

}
