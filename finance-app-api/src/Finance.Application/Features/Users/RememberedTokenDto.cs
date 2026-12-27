namespace Finance.Application.Features.Users;

/// <summary>Token of a kept session and when it stops working (UTC).</summary>
public sealed record RememberedTokenDto(string Token, DateTime ExpiresAt);
