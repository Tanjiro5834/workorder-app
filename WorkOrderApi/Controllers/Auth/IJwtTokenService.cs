using WorkOrderApi.Models;

namespace WorkOrderApp.Auth;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}