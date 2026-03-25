using System.Text.Json;
using TravelPlanner.Application.Integrations;

namespace TravelPlanner.Infrastructure.Integrations;

public sealed class OpenMeteoWeatherClient(HttpClient httpClient) : IWeatherClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<WeatherDailyForecast?> GetDailyForecastAsync(
        double latitude,
        double longitude,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var dateString = date.ToString("yyyy-MM-dd");
        var relativeUrl =
            $"v1/forecast?latitude={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
            "&timezone=UTC" +
            $"&start_date={dateString}&end_date={dateString}";

        using var response = await SendWithRetryAsync(relativeUrl, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<OpenMeteoResponse>(stream, JsonOptions, cancellationToken);
        if (payload?.daily?.time is null || payload.daily.time.Length == 0)
        {
            return null;
        }

        var firstDate = DateOnly.Parse(payload.daily.time[0], System.Globalization.CultureInfo.InvariantCulture);
        var min = payload.daily.temperature_2m_min?.FirstOrDefault() ?? 0;
        var max = payload.daily.temperature_2m_max?.FirstOrDefault() ?? 0;
        var code = payload.daily.weather_code?.FirstOrDefault() ?? 0;

        return new WeatherDailyForecast(firstDate, min, max, code);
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

    private sealed record OpenMeteoResponse(Daily? daily);

    private sealed record Daily(
        string[]? time,
        double[]? temperature_2m_max,
        double[]? temperature_2m_min,
        int[]? weather_code);
}

