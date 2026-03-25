using System.Net;
using System.Net.Http.Json;

namespace TravelPlanner.IntegrationTests;

public sealed class AuthEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task RegisterAndLogin_ShouldReturnJwtToken()
    {
        var registerResponse = await _client.PostAsJsonAsync("/auth/register", new
        {
            email = "authuser@example.com",
            password = "StrongPass123!"
        });
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var loginResponse = await _client.PostAsJsonAsync("/auth/login", new
        {
            email = "authuser@example.com",
            password = "StrongPass123!"
        });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrWhiteSpace(body?.AccessToken));
        Assert.Equal("Bearer", body?.TokenType);
    }

    private sealed record LoginResponse(string AccessToken, string TokenType, int ExpiresInSeconds);
}

