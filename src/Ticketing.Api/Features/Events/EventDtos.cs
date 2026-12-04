using Ticketing.Api.Domain;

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

public record EventListItem(
    Guid Id,
    string Name,
    DateTimeOffset StartsAt,
    string Location,
    int AvailableSeats
);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

public record SeatResponse(Guid Id, string Row, int Number, decimal Price, SeatStatus Status);

public record UpdateEventRequest(
    string Name,
    string? Description,
    DateTimeOffset StartsAt,
    string Location
);
