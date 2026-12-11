using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.Catalog.Domain.Events;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Catalog.Tests;

public sealed class CatalogTests
{
    private static readonly DateTime _now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime _startsAt = _now.AddDays(7);

    private static Money Price(decimal amount = 100) => new(amount, "EGP");

    private static Event NewEvent() => Event.Create("title", "description", Guid.NewGuid(), _startsAt, _now).Value;

    private static Event NewOnSaleEvent()
    {
        var e = NewEvent();
        e.SetPrice("VIP", Price());
        e.Publish(_now);
        return e;
    }

    [Fact]
    public void catalog_create_blank_title_should_error()
    {
        var catalog = Event.Create( string.Empty, "description", Guid.NewGuid(), _now.AddMinutes(3), _now);

        Assert.True(catalog.IsFailure);
        Assert.Equal(EventErrors.InvalidTitle, catalog.Error);
    }

    [Fact]
    public void create_empty_venue_returns_error()
    {
        var result = Event.Create("title", "description", Guid.Empty, _startsAt, _now);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.InvalidVenueId, result.Error);
    }

    [Fact]
    public void create_start_date_in_the_past_returns_error()
    {
        var result = Event.Create("title", "description", Guid.NewGuid(), _now.AddDays(-1), _now);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.InvalidStartDate, result.Error);
    }

    // Boundary: "in the future" means starting exactly _now is also invalid.
    [Fact]
    public void create_start_date_equal_to_now_returns_error()
    {
        var result = Event.Create("title", "description", Guid.NewGuid(), _now, _now);

        Assert.Equal(EventErrors.InvalidStartDate, result.Error);
    }

    [Fact]
    public void create_valid_event_starts_as_draft()
    {
        var result = Event.Create("title", "description", Guid.NewGuid(), _startsAt, _now);

        Assert.True(result.IsSuccess);
        Assert.Equal(EventStatus.Draft, result.Value.Status);
        Assert.Empty(result.Value.Prices);
    }

    // ---------- SetPrice ----------

    // Prices can only change in Draft. Setting a price on an on-sale event must fail.
    [Fact]
    public void set_price_when_not_draft_returns_error()
    {
        var e = NewOnSaleEvent();

        var result = e.SetPrice("Standard", Price());

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.StatusMustBeDraft, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void set_price_blank_section_returns_error(string section)
    {
        var e = NewEvent();

        var result = e.SetPrice(section, Price());

        Assert.True(result.IsFailure);
        Assert.Equal(EventPriceErrors.InvalidSection, result.Error);
    }

    // The "build first, then change the list" rule: a bad call must not destroy a good price.
    [Fact]
    public void set_price_blank_section_keeps_existing_price()
    {
        var e = NewEvent();
        e.SetPrice("VIP", Price(100));

        e.SetPrice("", Price(999));

        Assert.Single(e.Prices);
        Assert.Equal(100, e.GetPrice("VIP").Value.Amount);
    }

    [Fact]
    public void set_price_same_section_replaces_and_does_not_duplicate()
    {
        var e = NewEvent();
        e.SetPrice("VIP", Price(100));

        e.SetPrice("vip ", Price(150)); // different case and a trailing space: still the same section

        Assert.Single(e.Prices);
        Assert.Equal(150, e.Prices[0].Price.Amount);
    }

    [Fact]
    public void set_price_different_sections_are_kept_separately()
    {
        var e = NewEvent();
        e.SetPrice("VIP", Price(200));
        e.SetPrice("Standard", Price(80));

        Assert.Equal(2, e.Prices.Count);
    }

    // ---------- Publish ----------

    [Fact]
    public void publish_without_prices_returns_error()
    {
        var e = NewEvent();

        var result = e.Publish(_now);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.InvalidPriceList, result.Error);
    }

    // The start date can pass while the event is still a draft, so Publish must check it again.
    [Theory]
    [InlineData(0)]   // exactly at the start time
    [InlineData(60)]  // after it
    public void publish_when_start_date_passed_returns_error(int minutesAfterStart)
    {
        var e = NewEvent();
        e.SetPrice("VIP", Price());

        var result = e.Publish(_startsAt.AddMinutes(minutesAfterStart));

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.InvalidStartDate, result.Error);
    }

    [Fact]
    public void publish_success_sets_on_sale_and_raises_event()
    {
        var e = NewEvent();
        e.SetPrice("VIP", Price());

        var result = e.Publish(_now);

        Assert.True(result.IsSuccess);
        Assert.Equal(EventStatus.OnSale, e.Status);
        Assert.IsType<EventPublished>(Assert.Single(e.DomainEvents));
    }

    [Fact]
    public void publish_twice_returns_error_and_raises_only_one_event()
    {
        var e = NewOnSaleEvent();

        var second = e.Publish(_now);

        Assert.True(second.IsFailure);
        Assert.Equal(EventErrors.StatusMustBeDraft, second.Error);
        Assert.Single(e.DomainEvents.OfType<EventPublished>());
    }

    // ---------- Cancel ----------

    [Fact]
    public void cancel_draft_event_sets_cancelled_and_raises_event()
    {
        var e = NewEvent();

        var result = e.Cancel();

        Assert.True(result.IsSuccess);
        Assert.Equal(EventStatus.Cancelled, e.Status);
        Assert.IsType<EventCancelled>(Assert.Single(e.DomainEvents));
    }

    [Fact]
    public void cancel_on_sale_event_succeeds()
    {
        var e = NewOnSaleEvent();

        var result = e.Cancel();

        Assert.True(result.IsSuccess);
        Assert.Equal(EventStatus.Cancelled, e.Status);
    }

    // If you rename the error to CannotCancel (see my last message), change it here too.
    [Fact]
    public void cancel_already_cancelled_returns_error()
    {
        var e = NewEvent();
        e.Cancel();

        var second = e.Cancel();

        Assert.True(second.IsFailure);
        Assert.Equal(EventErrors.InvalidStatus, second.Error);
        Assert.Single(e.DomainEvents.OfType<EventCancelled>());
    }

    // ---------- Finish ----------

    [Fact]
    public void finish_on_sale_event_after_start_time_succeeds()
    {
        var e = NewOnSaleEvent();

        var result = e.Finish(_startsAt);

        Assert.True(result.IsSuccess);
        Assert.Equal(EventStatus.Finished, e.Status);
        Assert.Contains(e.DomainEvents, domainEvent => domainEvent is EventFinished);
    }

    [Fact]
    public void finish_on_sale_event_before_start_time_returns_error()
    {
        var e = NewOnSaleEvent();

        var result = e.Finish(_startsAt.AddMinutes(-1));

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.CannotFinish, result.Error);
        Assert.Equal(EventStatus.OnSale, e.Status);
    }

    [Fact]
    public void finish_draft_event_returns_error()
    {
        var e = NewEvent();

        var result = e.Finish(_startsAt);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.CannotFinish, result.Error);
        Assert.Equal(EventStatus.Draft, e.Status);
    }

    [Fact]
    public void finish_cancelled_event_returns_error()
    {
        var e = NewOnSaleEvent();
        e.Cancel();

        var result = e.Finish(_startsAt);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.CannotFinish, result.Error);
        Assert.Equal(EventStatus.Cancelled, e.Status);
    }

    // ---------- GetPrice ----------

    [Fact]
    public void get_price_existing_section_returns_price_ignoring_case()
    {
        var e = NewEvent();
        e.SetPrice("VIP", Price(200));

        var result = e.GetPrice("vip");

        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.Value.Amount);
    }

    // The bug this guards against: asking for VIP must not return Standard's price.
    [Fact]
    public void get_price_missing_section_returns_not_found()
    {
        var e = NewEvent();
        e.SetPrice("Standard", Price(80));

        var result = e.GetPrice("VIP");

        Assert.True(result.IsFailure);
        Assert.Equal(EventPriceErrors.PriceNotFound, result.Error);
        Assert.Equal(ResultType.NotFound, result.ResultType); // proves the error type maps to a 404
    }

    [Fact]
    public void get_price_blank_section_returns_error()
    {
        var e = NewEvent();

        var result = e.GetPrice(" ");

        Assert.True(result.IsFailure);
        Assert.Equal(EventPriceErrors.InvalidSection, result.Error);
    }

    [Fact]
    public void set_price_zero_returns_error()
    {
        var result = NewEvent().SetPrice("VIP", new Money(0, "EGP"));

        Assert.Equal(EventPriceErrors.InvalidPrice, result.Error);
    }
}
