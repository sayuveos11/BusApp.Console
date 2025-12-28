using System;
using System.ComponentModel.DataAnnotations;

namespace BusApp.Infrastructure.Models;

public abstract class VehicleModel
{
    public int Id { get; set; }
    public Guid Uid { get; set; } = Guid.NewGuid();

    [MaxLength(64)]
    public string Manufacturer { get; set; } = "";

    public int Year { get; set; }
}
