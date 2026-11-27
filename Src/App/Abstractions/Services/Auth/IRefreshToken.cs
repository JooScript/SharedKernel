using SharedKernel.App.Abstractions.Services.Base;
using SharedKernel.App.Dtos.User;
using SharedKernel.Domains.Models.RefreshToken;

namespace SharedKernel.App.Abstractions.Services.Auth;

public interface IRefreshToken : IBaseService<TbRefreshToken, RefreshTokenDto>
{
    public Task<bool> RefreshAsync(RefreshTokenDto tokenDto, CancellationToken cancellationToken);

    public Task<RefreshTokenDto?> GetByToken(string token, CancellationToken cancellationToken);

    RefreshTokenDto GenerateRefreshToken(Guid userId, Guid sessionId);

}
