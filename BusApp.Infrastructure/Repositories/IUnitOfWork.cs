using System.Threading.Tasks;

namespace BusApp.Infrastructure.Repositories;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}
