using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusApp.Infrastructure.Models;

public sealed class BusModel : VehicleModel
{
    [MaxLength(64)]
    public string ModelName { get; set; } = "";

    public int Capacity { get; set; }
    public double MileageKm { get; set; }
    public decimal PriceUsd { get; set; }

    // 1–1
    public BusPassportModel? Passport { get; set; }

    // 1–many
    public List<TripModel> Trips { get; set; } = new();

    // many–many
    public List<BusDriverModel> BusDrivers { get; set; } = new();
}
