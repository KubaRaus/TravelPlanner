using System.Net;
using System.Net.Http.Json;

namespace TravelPlanner.IntegrationTests;

public sealed class ApiValidationAndHealthTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task RootAndHealthEndpoints_ShouldReturnOk()
    {
        var rootResponse = await _client.GetAsync("/");
        var healthResponse = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, rootResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, healthResponse.StatusCode);

        var rootBody = await rootResponse.Content.ReadFromJsonAsync<RootResponse>();
        var healthBody = await healthResponse.Content.ReadFromJsonAsync<HealthResponse>();

        Assert.Equal("Travel Planner API", rootBody?.Service);
        Assert.Equal("ok", healthBody?.Status);
    }

    [Fact]
    public async Task Register_ShouldReturnBadRequest_ForInvalidEmail()
    {
        var response = await _client.PostAsJsonAsync("/auth/register", new
        {
            email = "invalid-email",
            password = "Password123!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal("Invalid email format.", body?.Error);
    }

    [Fact]
    public async Task CreateTrip_ShouldReturnBadRequest_ForInvalidDateRange()
    {
        var token = await _client.RegisterAndLoginAsync("validation@example.com");
        _client.SetBearer(token);

        var response = await _client.PostAsJsonAsync("/trips", new
        {
            name = "Broken trip",
            startDate = "2026-08-20",
            endDate = "2026-08-10"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal("EndDate cannot be before StartDate.", body?.Error);
    }

    private sealed record RootResponse(string Service, string Version, string Docs);
    private sealed record HealthResponse(string Status, string Message);
    private sealed record ErrorResponse(string Error);
}

