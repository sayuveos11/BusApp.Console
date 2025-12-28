using BusApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BusApp.Infrastructure.Services;

public sealed class CrudServiceAsync<T> : ICrudServiceAsync<T>
    where T : class
{
    private readonly IRepository<T> _repository;
    private readonly IUnitOfWork _uow;
    private readonly BusAppContext _context;

    public CrudServiceAsync(IRepository<T> repository, IUnitOfWork uow, BusAppContext context)
    {
        _repository = repository;
        _uow = uow;
        _context = context;
    }

    public async Task<bool> CreateAsync(T element)
    {
        if (element is null) return false;
        await _repository.AddAsync(element);
        return true;
    }

    public async Task<T?> ReadAsync(Guid id)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Uid") == id);
    }

    public Task<IEnumerable<T>> ReadAllAsync() => _repository.GetAllAsync();

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount));

        return await _context.Set<T>()
            .OrderBy(e => EF.Property<Guid>(e, "Uid"))
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToListAsync();
    }

    public Task<bool> UpdateAsync(T element)
    {
        if (element is null) return Task.FromResult(false);
        _repository.Update(element);
        return Task.FromResult(true);
    }

    public Task<bool> RemoveAsync(T element)
    {
        if (element is null) return Task.FromResult(false);
        _repository.Delete(element);
        return Task.FromResult(true);
    }

    public async Task<bool> SaveAsync()
        => (await _uow.SaveChangesAsync()) >= 0;
}
