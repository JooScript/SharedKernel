using SharedKernel.Domains.Types;
using System.Linq.Expressions;

namespace SharedKernel.App.Abstractions.Repos;

public interface ISharedKernelTableCmdRepo<Tb>
    where Tb : SharedKernelBaseTable
{
    Task<SaveResultType> AddAsync(Tb entity, CancellationToken cancellationToken);
    Task<bool> AddAsync(IEnumerable<Tb> entities, CancellationToken cancellationToken);

    Task<bool> UpdateAsync(Tb entity, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(IEnumerable<Tb> entities, CancellationToken cancellationToken);

    Task<bool> HardDeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> HardDeleteAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken);
    Task<bool> HardDeleteAsync(Expression<Func<Tb, bool>> filter, CancellationToken cancellationToken);
}