using BusApp.Infrastructure.Models;
using System;

namespace BusApp.ConsoleApp;

public static class BusFactory
{
    public static BusModel CreateNew()
    {
        return new BusModel
        {
            Uid = Guid.NewGuid(),
            Manufacturer = "MAN",
            ModelName = "Lion's City",
            Year = Random.Shared.Next(1995, DateTime.UtcNow.Year + 1),
            Capacity = Random.Shared.Next(12, 81),
            MileageKm = Math.Round(Random.Shared.NextDouble() * 900_000, 1),
            PriceUsd = (decimal)Math.Round(2_000 + Random.Shared.NextDouble() * 120_000, 2),

            Passport = new BusPassportModel
            {
                Vin = $"VIN-{Guid.NewGuid():N}".Substring(0, 16),
                IssuedAtUtc = DateTime.UtcNow
            },

            Trips =
            {
                new TripModel
                {
                    From="Kyiv",
                    To="Lviv",
                    DepartureUtc = DateTime.UtcNow.AddDays(Random.Shared.Next(1, 30)),
                    DistanceKm = 540
                }
            }
        };
    }
}
