namespace BusApp.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly BusAppContext _context;

    public UnitOfWork(BusAppContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync()
        => _context.SaveChangesAsync();
}
