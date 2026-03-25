using System.Net;
using System.Net.Http.Json;

namespace TravelPlanner.IntegrationTests;

public sealed class TripsEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task TripsFlow_ShouldCreateAndReadTripWithPlace_WhenAuthorized()
    {
        var token = await _client.RegisterAndLoginAsync("trips@example.com");
        _client.SetBearer(token);

        var createTripResponse = await _client.PostAsJsonAsync("/trips", new
        {
            name = "City break",
            startDate = "2026-06-10",
            endDate = "2026-06-15"
        });
        Assert.Equal(HttpStatusCode.Created, createTripResponse.StatusCode);
        var createdTrip = await createTripResponse.Content.ReadFromJsonAsync<TripDetailsResponse>();
        Assert.NotNull(createdTrip);

        var addPlaceResponse = await _client.PostAsJsonAsync($"/trips/{createdTrip!.Id}/places", new
        {
            name = "Main Square",
            query = "Krakow old town"
        });
        Assert.Equal(HttpStatusCode.Created, addPlaceResponse.StatusCode);

        var getTripResponse = await _client.GetAsync($"/trips/{createdTrip.Id}");
        Assert.Equal(HttpStatusCode.OK, getTripResponse.StatusCode);
        var trip = await getTripResponse.Content.ReadFromJsonAsync<TripDetailsResponse>();
        Assert.NotNull(trip);
        Assert.Single(trip!.Places);
        Assert.Equal("Main Square", trip.Places[0].Name);
    }

    [Fact]
    public async Task TripsEndpoints_ShouldRejectAnonymousRequests()
    {
        var response = await _client.GetAsync("/trips");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed record TripDetailsResponse(Guid Id, string Name, List<TripPlaceResponse> Places);
    private sealed record TripPlaceResponse(Guid Id, string Name, string? Query, double Latitude, double Longitude);
}

