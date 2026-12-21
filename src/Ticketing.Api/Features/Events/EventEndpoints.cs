using Microsoft.EntityFrameworkCore;
using Ticketing.Api.Data;
using Ticketing.Api.Domain;

namespace Ticketing.Api.Features.Events;

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/events").WithTags("Events");

        group
            .MapPost("/", CreateEvent)
            .WithName("CreateEvent")
            .RequireAuthorization("Organizer")
            .Produces<EventResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesValidationProblem();

        group.MapGet("/", ListEvents).WithName("ListEvents").Produces<PagedResult<EventListItem>>();

        group
            .MapGet("/{id:guid}", GetEvent)
            .WithName("GetEvent")
            .Produces<EventDetailsResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group
            .MapGet("/{id:guid}/seats", SeatMap)
            .WithName("GetEventSeats")
            .Produces<List<SeatResponse>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group
            .MapPut("/{id:guid}", UpdateEvent)
            .WithName("UpdateEvent")
            .RequireAuthorization("Organizer")
            .Produces<EventResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group
            .MapDelete("/{id:guid}", DeleteEvent)
            .WithName("DeleteEvent")
            .RequireAuthorization("Organizer")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<IResult> CreateEvent(
        CreateEventRequest request,
        AppDbContext db,
        CancellationToken ct
    )
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors["Name"] = ["Name is required"];
        if (string.IsNullOrWhiteSpace(request.Location))
            errors["Location"] = ["Location is required"];
        if (request.SeatLayout.Price < 0)
            errors["Price"] = ["Price must be 0 or more"];
        if (request.StartsAt <= DateTimeOffset.UtcNow)
            errors["StartsAt"] = ["Start time must be in the future"];
        if (request.SeatLayout.Rows < 1 || request.SeatLayout.Rows > 26)
            errors["Rows"] = ["Rows must be between 1 and 26"];
        if (request.SeatLayout.SeatsPerRow < 1)
            errors["SeatsPerRow"] = ["Seats per row must be at least 1"];
        if (request.SeatLayout.Rows * request.SeatLayout.SeatsPerRow > 2000)
            errors["SeatCap"] = ["Total seats cannot exceed 2000"];

        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        var ev = new Event
        {
            Name = request.Name,
            Description = request.Description,
            StartsAt = request.StartsAt,
            Location = request.Location,
            CreatedAt = DateTime.UtcNow,
        };

        var layout = request.SeatLayout;

        for (var r = 0; r < layout.Rows; r++)
        {
            for (var n = 1; n <= layout.SeatsPerRow; n++)
            {
                ev.Seats.Add(
                    new Seat
                    {
                        Row = ((char)('A' + r)).ToString(),
                        Number = n,
                        Price = layout.Price,
                    }
                );
            }
        }

        db.Events.Add(ev);

        await db.SaveChangesAsync(ct);

        var response = new EventResponse(ev.Id, ev.Name, ev.Description, ev.StartsAt, ev.Location);

        return Results.Created($"/api/events/{ev.Id}", response);
    }

    private static async Task<IResult> GetEvent(Guid id, AppDbContext db, CancellationToken ct)
    {
        var result = await db
            .Events.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EventDetailsResponse(
                e.Id,
                e.Name,
                e.Description,
                e.StartsAt,
                e.Location,
                e.Seats.Count(),
                e.Seats.Count(s => s.Status == SeatStatus.Available)
            ))
            .FirstOrDefaultAsync(ct);

        return result is null ? Results.NotFound() : Results.Ok(result);
    }

    private static async Task<IResult> ListEvents(
        AppDbContext db,
        CancellationToken ct,
        int page = 1,
        int pageSize = 20,
        string? name = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null
    )
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Events.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(e => e.Name.ToLower().Contains(name.ToLower()));
        if (from.HasValue)
            query = query.Where(e => e.StartsAt >= from);
        if (to.HasValue)
            query = query.Where(e => e.StartsAt <= to);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(e => e.StartsAt)
            .ThenBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EventListItem(
                e.Id,
                e.Name,
                e.StartsAt,
                e.Location,
                e.Seats.Count(s => s.Status == SeatStatus.Available)
            ))
            .ToListAsync(ct);

        return Results.Ok(new PagedResult<EventListItem>(items, page, pageSize, total));
    }

    private static async Task<IResult> SeatMap(Guid id, AppDbContext db, CancellationToken ct)
    {
        if (!await db.Events.AnyAsync(e => e.Id == id, ct))
            return Results.NotFound();

        var seats = await db
            .Seats.AsNoTracking()
            .Where(s => s.EventId == id)
            .OrderBy(s => s.Row)
            .ThenBy(s => s.Number)
            .Select(s => new SeatResponse(s.Id, s.Row, s.Number, s.Price, s.Status))
            .ToListAsync(ct);

        return Results.Ok(seats);
    }

    private static async Task<IResult> UpdateEvent(
        Guid id,
        UpdateEventRequest request,
        AppDbContext db,
        CancellationToken ct
    )
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors["Name"] = ["Name is required"];
        if (string.IsNullOrWhiteSpace(request.Location))
            errors["Location"] = ["Location is required"];
        if (request.StartsAt <= DateTimeOffset.UtcNow)
            errors["StartsAt"] = ["Start time must be in the future"];

        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        var ev = await db.Events.FirstOrDefaultAsync(e => e.Id == id, ct);

        if (ev == null)
            return Results.NotFound();

        ev.Name = request.Name;
        ev.Description = request.Description;
        ev.Location = request.Location;
        ev.StartsAt = request.StartsAt;

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new EventResponse(ev.Id, ev.Name, ev.Description, ev.StartsAt, ev.Location)
        );
    }

    private static async Task<IResult> DeleteEvent(Guid id, AppDbContext db, CancellationToken ct)
    {
        var ev = await db.Events.FirstOrDefaultAsync(e => e.Id == id, ct);

        if (ev == null)
            return Results.NotFound();

        if (await db.Bookings.AnyAsync(b => b.Seat.EventId == id, ct))
            return Results.Problem(
                title: "Bookings found",
                detail: "Event already has seats booked",
                statusCode: StatusCodes.Status409Conflict
            );

        db.Events.Remove(ev);

        await db.SaveChangesAsync(ct);

        return Results.NoContent();
    }
}
