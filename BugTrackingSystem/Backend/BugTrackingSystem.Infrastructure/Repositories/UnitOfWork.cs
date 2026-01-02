using BugTrackingSystem.Core.Entities;
using BugTrackingSystem.Core.Interfaces;
using BugTrackingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace BugTrackingSystem.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public IRepository<Bug> Bugs { get; }
    public IRepository<BugAttachment> BugAttachments { get; }
    public IRepository<BugComment> BugComments { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Bugs = new Repository<Bug>(context);
        BugAttachments = new Repository<BugAttachment>(context);
        BugComments = new Repository<BugComment>(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
