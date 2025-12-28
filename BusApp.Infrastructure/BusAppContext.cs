using BusApp.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace BusApp.Infrastructure;

public sealed class BusAppContext : DbContext
{
    public BusAppContext(DbContextOptions<BusAppContext> options) : base(options) { }

    public DbSet<VehicleModel> Vehicles => Set<VehicleModel>();
    public DbSet<BusModel> Buses => Set<BusModel>();
    public DbSet<BusPassportModel> BusPassports => Set<BusPassportModel>();
    public DbSet<TripModel> Trips => Set<TripModel>();
    public DbSet<DriverModel> Drivers => Set<DriverModel>();
    public DbSet<BusDriverModel> BusDrivers => Set<BusDriverModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TPT
        modelBuilder.Entity<VehicleModel>().ToTable("Vehicles");
        modelBuilder.Entity<BusModel>().ToTable("Buses");

        modelBuilder.Entity<VehicleModel>()
            .HasIndex(v => v.Uid)
            .IsUnique();

        // 1–1
        modelBuilder.Entity<BusModel>()
            .HasOne(b => b.Passport)
            .WithOne(p => p.Bus)
            .HasForeignKey<BusPassportModel>(p => p.BusId)
            .OnDelete(DeleteBehavior.Cascade);

        // 1–many
        modelBuilder.Entity<BusModel>()
            .HasMany(b => b.Trips)
            .WithOne(t => t.Bus)
            .HasForeignKey(t => t.BusId)
            .OnDelete(DeleteBehavior.Cascade);

        // many–many via join
        modelBuilder.Entity<BusDriverModel>()
            .HasKey(x => new { x.BusId, x.DriverId });

        modelBuilder.Entity<BusDriverModel>()
            .HasOne(x => x.Bus)
            .WithMany(b => b.BusDrivers)
            .HasForeignKey(x => x.BusId);

        modelBuilder.Entity<BusDriverModel>()
            .HasOne(x => x.Driver)
            .WithMany(d => d.BusDrivers)
            .HasForeignKey(x => x.DriverId);

        modelBuilder.Entity<BusModel>()
            .Property(b => b.PriceUsd)
            .HasPrecision(18, 2);
    }
}
