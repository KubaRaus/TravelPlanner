using Microsoft.EntityFrameworkCore;
using TravelPlanner.Application.Trips;
using TravelPlanner.Application.Users;

namespace TravelPlanner.Infrastructure.Data;

public sealed class TravelPlannerDbContext : DbContext
{
    public TravelPlannerDbContext(DbContextOptions<TravelPlannerDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripPlace> TripPlaces => Set<TripPlace>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(b =>
        {
            b.ToTable("users");
            b.HasKey(x => x.Id);
            b.Property(x => x.Email).HasMaxLength(320).IsRequired();
            b.HasIndex(x => x.Email).IsUnique();
            b.Property(x => x.PasswordHash).IsRequired();
            b.Property(x => x.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<Trip>(b =>
        {
            b.ToTable("trips");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.StartDate).IsRequired();
            b.Property(x => x.EndDate).IsRequired();
            b.Property(x => x.CreatedAt).IsRequired();

            b.HasMany(x => x.Places)
                .WithOne()
                .HasForeignKey(p => p.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => new { x.UserId, x.CreatedAt });
        });

        modelBuilder.Entity<TripPlace>(b =>
        {
            b.ToTable("trip_places");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Query).HasMaxLength(500);
            b.Property(x => x.Latitude).IsRequired();
            b.Property(x => x.Longitude).IsRequired();
            b.Property(x => x.CreatedAt).IsRequired();
            b.HasIndex(x => x.TripId);
        });
    }
}

