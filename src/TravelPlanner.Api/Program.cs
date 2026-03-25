using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TravelPlanner.Application.Integrations;
using TravelPlanner.Application.Security;
using TravelPlanner.Application.Trips;
using TravelPlanner.Application.Users;
using TravelPlanner.Infrastructure;
using TravelPlanner.Infrastructure.Data;
using TravelPlanner.Infrastructure.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

if (app.Configuration.GetValue("RunMigrationsOnStartup", true))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TravelPlannerDbContext>();
    db.Database.Migrate();
}

app.MapPost("/auth/register", async (
    RegisterRequest request,
    TravelPlannerDbContext dbContext,
    IPasswordHasher passwordHasher,
    CancellationToken cancellationToken) =>
{
    if (!IsValidEmail(request.Email))
    {
        return Results.BadRequest(new { error = "Invalid email format." });
    }

    if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
    {
        return Results.BadRequest(new { error = "Password must have at least 8 characters." });
    }

    var normalizedEmail = request.Email.Trim().ToLowerInvariant();
    var emailTaken = await dbContext.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
    if (emailTaken)
    {
        return Results.Conflict(new { error = "Email already in use." });
    }

    var user = new User
    {
        Id = Guid.NewGuid(),
        Email = normalizedEmail,
        PasswordHash = passwordHasher.Hash(request.Password),
        CreatedAt = DateTimeOffset.UtcNow
    };

    dbContext.Users.Add(user);
    await dbContext.SaveChangesAsync(cancellationToken);

    return Results.Created($"/users/{user.Id}", new RegisterResponse(user.Id, user.Email, user.CreatedAt));
});

app.MapPost("/auth/login", async (
    LoginRequest request,
    TravelPlannerDbContext dbContext,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    CancellationToken cancellationToken) =>
{
    var normalizedEmail = request.Email.Trim().ToLowerInvariant();
    var user = await dbContext.Users.SingleOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
    if (user is null || !passwordHasher.Verify(user.PasswordHash, request.Password))
    {
        return Results.Unauthorized();
    }

    var token = jwtTokenService.CreateAccessToken(user.Id, user.Email);
    return Results.Ok(new LoginResponse(token, "Bearer", jwtTokenService.GetAccessTokenLifetimeSeconds()));
});

var secured = app.MapGroup(string.Empty).RequireAuthorization();

secured.MapPost("/trips", async (
    CreateTripRequest request,
    ClaimsPrincipal principal,
    TravelPlannerDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    if (!TryGetCurrentUserId(principal, out var userId))
    {
        return Results.Unauthorized();
    }

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new { error = "Trip name is required." });
    }

    if (request.EndDate < request.StartDate)
    {
        return Results.BadRequest(new { error = "EndDate cannot be before StartDate." });
    }

    var trip = new Trip
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        Name = request.Name.Trim(),
        StartDate = request.StartDate,
        EndDate = request.EndDate,
        CreatedAt = DateTimeOffset.UtcNow
    };

    dbContext.Trips.Add(trip);
    await dbContext.SaveChangesAsync(cancellationToken);

    return Results.Created($"/trips/{trip.Id}", ToTripDetailsResponse(trip));
});

secured.MapGet("/trips", async (
    ClaimsPrincipal principal,
    TravelPlannerDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    if (!TryGetCurrentUserId(principal, out var userId))
    {
        return Results.Unauthorized();
    }

    var trips = await dbContext.Trips
        .AsNoTracking()
        .Where(t => t.UserId == userId)
        .OrderByDescending(t => t.CreatedAt)
        .Select(t => new TripListItemResponse(t.Id, t.Name, t.StartDate, t.EndDate, t.CreatedAt))
        .ToListAsync(cancellationToken);

    return Results.Ok(trips);
});

secured.MapGet("/trips/{id:guid}", async (
    Guid id,
    ClaimsPrincipal principal,
    TravelPlannerDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    if (!TryGetCurrentUserId(principal, out var userId))
    {
        return Results.Unauthorized();
    }

    var trip = await dbContext.Trips
        .AsNoTracking()
        .Include(t => t.Places)
        .SingleOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);

    return trip is null ? Results.NotFound() : Results.Ok(ToTripDetailsResponse(trip));
});

secured.MapPost("/trips/{id:guid}/places", async (
    Guid id,
    AddTripPlaceRequest request,
    ClaimsPrincipal principal,
    TravelPlannerDbContext dbContext,
    IGeocodingClient geocodingClient,
    CancellationToken cancellationToken) =>
{
    if (!TryGetCurrentUserId(principal, out var userId))
    {
        return Results.Unauthorized();
    }

    if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Query))
    {
        return Results.BadRequest(new { error = "Name and query are required." });
    }

    var trip = await dbContext.Trips
        .Include(t => t.Places)
        .SingleOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);

    if (trip is null)
    {
        return Results.NotFound();
    }

    var geocodedPlace = await geocodingClient.GeocodeAsync(request.Query, cancellationToken);
    if (geocodedPlace is null)
    {
        return Results.NotFound(new { error = "No location found for query." });
    }

    var place = new TripPlace
    {
        Id = Guid.NewGuid(),
        TripId = trip.Id,
        Name = request.Name.Trim(),
        Query = request.Query.Trim(),
        Latitude = geocodedPlace.Latitude,
        Longitude = geocodedPlace.Longitude,
        CreatedAt = DateTimeOffset.UtcNow
    };

    dbContext.TripPlaces.Add(place);
    await dbContext.SaveChangesAsync(cancellationToken);

    return Results.Created(
        $"/trips/{trip.Id}/places/{place.Id}",
        new TripPlaceResponse(place.Id, place.Name, place.Query, place.Latitude, place.Longitude, place.CreatedAt));
});

secured.MapGet("/places/geocode", async (
    string query,
    IGeocodingClient geocodingClient,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(query))
    {
        return Results.BadRequest(new { error = "Query is required." });
    }

    var results = await geocodingClient.SearchAsync(query, cancellationToken);
    return Results.Ok(results.Select(r => new GeocodeResponse(r.DisplayName, r.Latitude, r.Longitude)));
});

secured.MapGet("/weather", async (
    double lat,
    double lon,
    DateOnly? date,
    IWeatherClient weatherClient,
    CancellationToken cancellationToken) =>
{
    var requestedDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
    var forecast = await weatherClient.GetDailyForecastAsync(lat, lon, requestedDate, cancellationToken);
    if (forecast is null)
    {
        return Results.NotFound(new { error = "No weather data for given date/location." });
    }

    return Results.Ok(new WeatherResponse(
        forecast.Date,
        forecast.TemperatureMin,
        forecast.TemperatureMax,
        forecast.WeatherCode));
});

app.Run();

static bool TryGetCurrentUserId(ClaimsPrincipal principal, out Guid userId)
{
    var claim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
    return Guid.TryParse(claim, out userId);
}

static bool IsValidEmail(string email)
{
    if (string.IsNullOrWhiteSpace(email))
    {
        return false;
    }

    try
    {
        _ = new System.Net.Mail.MailAddress(email);
        return true;
    }
    catch
    {
        return false;
    }
}

static TripDetailsResponse ToTripDetailsResponse(Trip trip)
{
    var places = trip.Places
        .OrderBy(p => p.CreatedAt)
        .Select(p => new TripPlaceResponse(p.Id, p.Name, p.Query, p.Latitude, p.Longitude, p.CreatedAt))
        .ToArray();

    return new TripDetailsResponse(trip.Id, trip.Name, trip.StartDate, trip.EndDate, trip.CreatedAt, places);
}

public sealed record RegisterRequest(string Email, string Password);
public sealed record RegisterResponse(Guid Id, string Email, DateTimeOffset CreatedAt);
public sealed record LoginRequest(string Email, string Password);
public sealed record LoginResponse(string AccessToken, string TokenType, int ExpiresInSeconds);

public sealed record CreateTripRequest(string Name, DateOnly StartDate, DateOnly EndDate);
public sealed record AddTripPlaceRequest(string Name, string Query);

public sealed record TripListItemResponse(
    Guid Id,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    DateTimeOffset CreatedAt);

public sealed record TripDetailsResponse(
    Guid Id,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    DateTimeOffset CreatedAt,
    IReadOnlyCollection<TripPlaceResponse> Places);

public sealed record TripPlaceResponse(
    Guid Id,
    string Name,
    string? Query,
    double Latitude,
    double Longitude,
    DateTimeOffset CreatedAt);

public sealed record GeocodeResponse(string DisplayName, double Latitude, double Longitude);
public sealed record WeatherResponse(DateOnly Date, double TemperatureMin, double TemperatureMax, int WeatherCode);

public partial class Program;
