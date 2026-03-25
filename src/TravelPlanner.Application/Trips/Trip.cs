namespace TravelPlanner.Application.Trips;

public sealed class Trip
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public required string Name { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public List<TripPlace> Places { get; set; } = new();
}

