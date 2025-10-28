using Microsoft.EntityFrameworkCore;

namespace MyApp.Domain.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DbContext _context;

    public UnitOfWork(DbContext context)
    {
        _context = context;
    }

    public async Task CommitAsync() => await _context.SaveChangesAsync();

    public void Rollback() => _context.ChangeTracker.Clear();
}