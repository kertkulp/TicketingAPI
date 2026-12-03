namespace Ticketing.Api.Features.Events;

public record SeatLayout(int Rows, int SeatsPerRow, decimal Price);

public record CreateEventRequest(
    string Name,
    string? Description,
    DateTimeOffset StartsAt,
    string Location,
    SeatLayout SeatLayout
);

public record EventResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTimeOffset StartsAt,
    string Location
);

public record EventDetailsResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTimeOffset StartsAt,
    string Location,
    int TotalSeats,
    int AvailableSeats
);
