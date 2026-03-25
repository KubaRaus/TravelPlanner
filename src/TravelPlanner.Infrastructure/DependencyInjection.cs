using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelPlanner.Application.Integrations;
using TravelPlanner.Application.Security;
using TravelPlanner.Infrastructure.Data;
using TravelPlanner.Infrastructure.Integrations;
using TravelPlanner.Infrastructure.Options;
using TravelPlanner.Infrastructure.Security;

namespace TravelPlanner.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<ExternalApisOptions>(configuration.GetSection(ExternalApisOptions.SectionName));

        services.AddDbContext<TravelPlannerDbContext>(options =>
        {
            var databaseProvider = configuration["DatabaseProvider"];
            var connectionString = configuration.GetConnectionString("Postgres");
            if (string.Equals(databaseProvider, "Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(connectionString);
                return;
            }

            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IPasswordHasher, AspNetPasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        var externalApiOptions = configuration.GetSection(ExternalApisOptions.SectionName).Get<ExternalApisOptions>()
            ?? new ExternalApisOptions();

        services.AddHttpClient<IGeocodingClient, NominatimGeocodingClient>(client =>
        {
            client.BaseAddress = new Uri(externalApiOptions.NominatimBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("TravelPlannerApi/1.0");
        });

        services.AddHttpClient<IWeatherClient, OpenMeteoWeatherClient>(client =>
        {
            client.BaseAddress = new Uri(externalApiOptions.OpenMeteoBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}

