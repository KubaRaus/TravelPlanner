namespace TravelPlanner.Infrastructure.Options;

public sealed class ExternalApisOptions
{
    public const string SectionName = "ExternalApis";

    public string NominatimBaseUrl { get; set; } = "https://nominatim.openstreetmap.org/";
    public string OpenMeteoBaseUrl { get; set; } = "https://api.open-meteo.com/";
}

