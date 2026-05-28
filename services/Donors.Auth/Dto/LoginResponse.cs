namespace Donors.Auth.Dto;

public sealed record LoginResponse(string Token, DateTime ExpiresAt);
