using Microsoft.EntityFrameworkCore;
using SharedKernel.App.Abstractions.Repos;
using SharedKernel.App.Abstractions.Services.Auth;
using SharedKernel.Domains.Models.RefreshToken;
using SharedKernel.Domains.Types;

namespace SharedKernel.Api.Services;

public class UserSessionService(
    ISharedKernelTableCmdRepo<TbUserSession> userSessionCmdRepo) :
    IUserSessionService
{
    public Task<SaveResultType> AddAsync(
        string UserAgent,
        string IpAddress,
        Guid userId,
        CancellationToken cancellationToken)
    {
        return userSessionCmdRepo.AddAsync(new TbUserSession
        {
            UserId = userId,
            UserAgent = UserAgent,
            IpAddress = IpAddress,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);
    }
}
