namespace SharedKernel.App.Abstractions.Repos;

public interface ISharedKernelUnitOfWork : IAsyncDisposable
{
    Task BeginTransactionAsync();

    Task CommitAsync();

    Task RollbackAsync();

    Task<int> SaveChangesAsync();
}
