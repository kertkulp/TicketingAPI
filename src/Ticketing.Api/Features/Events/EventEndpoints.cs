using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Ticketing.Api.Data;
using Ticketing.Api.Domain;

namespace Ticketing.Api.Features.Events;

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/events").WithTags("Events");

        group.MapPost("/", CreateEvent);

        group.MapGet("/{id:guid}", GetEvent);
    }

    public static async Task<IResult> CreateEvent(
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

    public static async Task<IResult> GetEvent(Guid id, AppDbContext db, CancellationToken ct)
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
}
