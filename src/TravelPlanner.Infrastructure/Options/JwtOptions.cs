namespace TravelPlanner.Infrastructure.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "TravelPlanner";
    public string Audience { get; set; } = "TravelPlanner.Client";
    public string SigningKey { get; set; } = "super-secret-signing-key-change-me";
    public int AccessTokenMinutes { get; set; } = 60;
}

