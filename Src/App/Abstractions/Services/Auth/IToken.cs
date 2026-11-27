using System.Security.Claims;

namespace SharedKernel.App.Abstractions.Services.Auth;

public interface IToken
{
    string GenerateAccessToken(IEnumerable<Claim> claims);

}