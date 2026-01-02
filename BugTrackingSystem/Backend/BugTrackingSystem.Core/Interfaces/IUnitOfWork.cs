using BugTrackingSystem.Core.Entities;

namespace BugTrackingSystem.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Bug> Bugs { get; }
    IRepository<BugAttachment> BugAttachments { get; }
    IRepository<BugComment> BugComments { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
