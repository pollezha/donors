namespace Donors.Shared.Auth;

public sealed class JwtOptions
{
    public string SigningKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = "donors-auth";
    public string Audience { get; init; } = "donors";
    public int LifetimeDays { get; init; } = 7;
}
