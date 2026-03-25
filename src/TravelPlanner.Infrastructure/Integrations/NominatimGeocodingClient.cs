using System.Text.Json;
using TravelPlanner.Application.Integrations;

namespace TravelPlanner.Infrastructure.Integrations;

public sealed class NominatimGeocodingClient(HttpClient httpClient) : IGeocodingClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<GeocodingResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Array.Empty<GeocodingResult>();
        }

        var relativeUrl = $"search?format=jsonv2&limit=5&q={Uri.EscapeDataString(query)}";
        using var response = await SendWithRetryAsync(relativeUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<List<NominatimResponse>>(stream, JsonOptions, cancellationToken)
            ?? new List<NominatimResponse>();

        return payload
            .Where(x => double.TryParse(x.lat, out _) && double.TryParse(x.lon, out _))
            .Select(x => new GeocodingResult(
                x.display_name ?? string.Empty,
                double.Parse(x.lat!, System.Globalization.CultureInfo.InvariantCulture),
                double.Parse(x.lon!, System.Globalization.CultureInfo.InvariantCulture)))
            .ToArray();
    }

    public async Task<GeocodingResult?> GeocodeAsync(string query, CancellationToken cancellationToken = default)
    {
        var results = await SearchAsync(query, cancellationToken);
        return results.FirstOrDefault();
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(string relativeUrl, CancellationToken cancellationToken)
    {
        HttpResponseMessage? lastResponse = null;

        for (var attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                var response = await httpClient.GetAsync(relativeUrl, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                lastResponse = response;
                if (attempt == 2)
                {
                    return response;
                }
            }
            catch (HttpRequestException) when (attempt < 2)
            {
            }
            catch (TaskCanceledException) when (attempt < 2 && !cancellationToken.IsCancellationRequested)
            {
            }

            await Task.Delay(200 * attempt, cancellationToken);
        }

        return lastResponse ?? new HttpResponseMessage(System.Net.HttpStatusCode.BadGateway);
    }

    private sealed record NominatimResponse(string? display_name, string? lat, string? lon);
}

