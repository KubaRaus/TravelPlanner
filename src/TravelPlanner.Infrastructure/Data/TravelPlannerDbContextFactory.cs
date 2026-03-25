using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TravelPlanner.Infrastructure.Data;

public sealed class TravelPlannerDbContextFactory : IDesignTimeDbContextFactory<TravelPlannerDbContext>
{
    public TravelPlannerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TravelPlannerDbContext>();

        var connectionString =
            Environment.GetEnvironmentVariable("TRAVELPLANNER_CONNECTIONSTRING")
            ?? "Host=localhost;Port=5432;Database=travelplanner;Username=postgres;Password=postgres";

        optionsBuilder.UseNpgsql(connectionString);

        return new TravelPlannerDbContext(optionsBuilder.Options);
    }
}

