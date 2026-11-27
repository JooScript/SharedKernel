using SharedKernel.Domains.Types;

namespace SharedKernel.App.Abstractions.Services.Auth;

public interface IUserSessionService
{
    Task<SaveResultType> AddAsync(
        string UserAgent,
        string IpAddress,
        Guid userId,
        CancellationToken cancellationToken);
}