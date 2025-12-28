namespace BusApp.Infrastructure.Models;

public sealed class BusDriverModel
{
    public int BusId { get; set; }
    public BusModel Bus { get; set; } = null!;

    public int DriverId { get; set; }
    public DriverModel Driver { get; set; } = null!;
}
