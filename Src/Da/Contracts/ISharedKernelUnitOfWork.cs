namespace SharedKernel.Da.Contracts;

public interface ISharedKernelUnitOfWork : IAsyncDisposable
{
    Task BeginTransactionAsync();

    Task CommitAsync();

    Task RollbackAsync();

    Task<int> SaveChangesAsync();
}
