namespace Ticketing.Api.Domain;

public class Booking
{
    public Guid Id { get; set; }
    public Guid SeatId { get; set; }
    public Seat Seat { get; set; } = null!;
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTimeOffset CreatedAt { get; set; }
}
