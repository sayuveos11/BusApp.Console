using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BusApp.Infrastructure;

public sealed class BusAppContextFactory
    : IDesignTimeDbContextFactory<BusAppContext>
{
    public BusAppContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BusAppContext>();

        optionsBuilder.UseSqlite(
            "Data Source=C:\\Users\\Kallinberg\\source\\repos\\BusApp.Console\\busapp.sqlite"
        );

        return new BusAppContext(optionsBuilder.Options);
    }
}
