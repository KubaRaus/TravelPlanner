using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TravelPlanner.Application.Integrations;
using TravelPlanner.Infrastructure.Data;

namespace TravelPlanner.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _sqliteFilePath = Path.Combine(Path.GetTempPath(), $"travelplanner-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RunMigrationsOnStartup"] = "false",
                ["DatabaseProvider"] = "Sqlite",
                ["ConnectionStrings:Postgres"] = $"Data Source={_sqliteFilePath}",
                ["Jwt:SigningKey"] = "integration-tests-signing-key-1234567890",
                ["Jwt:Issuer"] = "TravelPlanner",
                ["Jwt:Audience"] = "TravelPlanner.Client",
                ["Jwt:AccessTokenMinutes"] = "60"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IGeocodingClient>();
            services.RemoveAll<IWeatherClient>();

            services.AddSingleton<IGeocodingClient, StubGeocodingClient>();
            services.AddSingleton<IWeatherClient, StubWeatherClient>();

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<TravelPlannerDbContext>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        });
    }

}

public static class TestAuthExtensions
{
    public static async Task<string> RegisterAndLoginAsync(this HttpClient client, string email = "test@example.com")
    {
        var registerResponse = await client.PostAsJsonAsync("/auth/register", new { email, password = "Password123!" });
        registerResponse.EnsureSuccessStatusCode();

        var loginResponse = await client.PostAsJsonAsync("/auth/login", new { email, password = "Password123!" });
        loginResponse.EnsureSuccessStatusCode();

        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.AccessToken;
    }

    public static void SetBearer(this HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private sealed record LoginResponse(string AccessToken, string TokenType, int ExpiresInSeconds);
}

public sealed class StubGeocodingClient : IGeocodingClient
{
    public Task<IReadOnlyList<GeocodingResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var results = new List<GeocodingResult>
        {
            new("Krakow, Poland", 50.06143, 19.93658),
            new("Warsaw, Poland", 52.22977, 21.01178)
        };

        return Task.FromResult<IReadOnlyList<GeocodingResult>>(results);
    }

    public async Task<GeocodingResult?> GeocodeAsync(string query, CancellationToken cancellationToken = default)
    {
        var results = await SearchAsync(query, cancellationToken);
        return results.FirstOrDefault();
    }
}

public sealed class StubWeatherClient : IWeatherClient
{
    public Task<WeatherDailyForecast?> GetDailyForecastAsync(
        double latitude,
        double longitude,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<WeatherDailyForecast?>(new WeatherDailyForecast(date, 8.2, 17.4, 2));
    }
}

