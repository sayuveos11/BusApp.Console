using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusApp.Infrastructure.Models;

public sealed class DriverModel
{
    public int Id { get; set; }

    [MaxLength(80)]
    public string FullName { get; set; } = "";

    public int ExperienceYears { get; set; }

    public List<BusDriverModel> BusDrivers { get; set; } = new();
}
    