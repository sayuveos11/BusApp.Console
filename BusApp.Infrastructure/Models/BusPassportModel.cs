using System;
using System.ComponentModel.DataAnnotations;

namespace BusApp.Infrastructure.Models;

public sealed class BusPassportModel
{
    public int Id { get; set; }

    [MaxLength(32)]
    public string Vin { get; set; } = "";

    public DateTime IssuedAtUtc { get; set; }

    public int BusId { get; set; }
    public BusModel Bus { get; set; } = null!;
}
