namespace TravelPlanner.Application.Integrations;

public interface IWeatherClient
{
    Task<WeatherDailyForecast?> GetDailyForecastAsync(
        double latitude,
        double longitude,
        DateOnly date,
        CancellationToken cancellationToken = default);
}

public sealed record WeatherDailyForecast(
    DateOnly Date,
    double TemperatureMin,
    double TemperatureMax,
    int WeatherCode
);

