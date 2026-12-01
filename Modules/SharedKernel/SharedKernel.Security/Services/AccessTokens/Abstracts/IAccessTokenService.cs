using SharedKernel.Security.DTOs.AccessTokens;

namespace SharedKernel.Security.Services.AccessTokens.Abstracts
{
    public interface IAccessTokenService
    {
        AccessTokenResult Generate(string subject, string email);
    }
}
