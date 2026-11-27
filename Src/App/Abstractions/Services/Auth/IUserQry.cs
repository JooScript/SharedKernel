using SharedKernel.App.Dtos.User;
using System.Security.Claims;

namespace SharedKernel.App.Abstractions.Services.Auth;

public interface IUserQry
{
    Guid LoggedInUserId { get; }

    Task<UserDto?> GetByIdAsync(Guid userId);

    Task<UserDto?> GetByEmailAsync(string email);

    Guid GetLoggedInUserId();

    Task<IEnumerable<string>> GetUserRolesAsync(Guid userId);

    Task<(Claim[] claims, UserDto user)> GetClaims(Guid userId);

    Task<(Claim[] claims, UserDto user)> GetClaims(string email);

    Task<bool> IsExistsAsync(Guid userId);

}
