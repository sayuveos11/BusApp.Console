using System;
using System.ComponentModel.DataAnnotations;

namespace BusApp.Infrastructure.Models;

public sealed class TripModel
{
    public int Id { get; set; }

    [MaxLength(64)]
    public string From { get; set; } = "";

    [MaxLength(64)]
    public string To { get; set; } = "";

    public DateTime DepartureUtc { get; set; }
    public double DistanceKm { get; set; }

    public int BusId { get; set; }
    public BusModel Bus { get; set; } = null!;
}
