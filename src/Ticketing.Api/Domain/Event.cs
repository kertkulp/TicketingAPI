namespace Ticketing.Api.Domain;

public class Event
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public required string Location { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<Seat> Seats { get; set; } = [];
}
