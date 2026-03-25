using System.Net;
using System.Net.Http.Json;

namespace TravelPlanner.IntegrationTests;

public sealed class ExternalEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GeocodeAndWeatherEndpoints_ShouldReturnData()
    {
        var token = await _client.RegisterAndLoginAsync("external@example.com");
        _client.SetBearer(token);

        var geocodeResponse = await _client.GetAsync("/places/geocode?query=Krakow");
        Assert.Equal(HttpStatusCode.OK, geocodeResponse.StatusCode);
        var geocodeBody = await geocodeResponse.Content.ReadFromJsonAsync<List<GeocodeResponse>>();
        Assert.NotNull(geocodeBody);
        Assert.NotEmpty(geocodeBody!);

        var weatherResponse = await _client.GetAsync("/weather?lat=50.06143&lon=19.93658&date=2026-06-11");
        Assert.Equal(HttpStatusCode.OK, weatherResponse.StatusCode);
        var weatherBody = await weatherResponse.Content.ReadFromJsonAsync<WeatherResponse>();
        Assert.NotNull(weatherBody);
        Assert.Equal(2, weatherBody!.WeatherCode);
    }

    private sealed record GeocodeResponse(string DisplayName, double Latitude, double Longitude);
    private sealed record WeatherResponse(DateOnly Date, double TemperatureMin, double TemperatureMax, int WeatherCode);
}

