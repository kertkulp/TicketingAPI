using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

using Ticketing.Api.Features.Events;

public class EventEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Create_then_get_returns_the_event()
    {
        var client = factory.CreateClient();

        var request = new CreateEventRequest(
            "Test event name",
            "This is a description",
            DateTimeOffset.UtcNow.AddDays(30),
            "where it's happening",
            new SeatLayout(2, 5, 20m)
        );

        // Create
        var createResponse = await client.PostAsJsonAsync("/api/events", request);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<EventResponse>();
        Assert.NotNull(created);

        // Read it back
        var getResponse = await client.GetAsync($"/api/events/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetched = await getResponse.Content.ReadFromJsonAsync<EventDetailsResponse>();
        Assert.NotNull(fetched);
        Assert.Equal(request.Name, fetched.Name);
        Assert.Equal(request.Location, fetched.Location);
        Assert.Equal(10, fetched.TotalSeats);
        Assert.Equal(10, fetched.AvailableSeats);
    }
}