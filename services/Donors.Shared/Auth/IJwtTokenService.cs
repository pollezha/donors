namespace Donors.Shared.Auth;

public readonly record struct IssuedToken(string Token, DateTime ExpiresAt);

public interface IJwtTokenService
{
    IssuedToken Issue(string subject, DateTime now);
    System.Security.Claims.ClaimsPrincipal? Validate(string token);
}
