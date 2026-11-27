using Microsoft.EntityFrameworkCore;
using SharedKernel.Domains.Types;

namespace SharedKernel.Bl.Contracts.Auth;

public interface IUserSessionService
{
    Task<SaveResultType> AddAsync(
        string UserAgent,
        string IpAddress,
        Guid userId,
        CancellationToken cancellationToken);
}