namespace TravelPlanner.Application.Integrations;

public interface IGeocodingClient
{
    Task<IReadOnlyList<GeocodingResult>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<GeocodingResult?> GeocodeAsync(string query, CancellationToken cancellationToken = default);
}

public sealed record GeocodingResult(
    string DisplayName,
    double Latitude,
    double Longitude
);

