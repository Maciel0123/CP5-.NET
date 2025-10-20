using SafeScribe.Api.Models;

namespace SafeScribe.Api.Services;

public interface ITokenService
{
    (string token, DateTime expiresAtUtc) GenerateAccessToken(User user);
}
