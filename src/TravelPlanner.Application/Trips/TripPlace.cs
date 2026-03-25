namespace TravelPlanner.Application.Trips;

public sealed class TripPlace
{
    public Guid Id { get; set; }
    public Guid TripId { get; set; }

    public required string Name { get; set; }
    public string? Query { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}

