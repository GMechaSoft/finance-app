using System.Text.Json.Serialization;

namespace Finance.Application.Features.Users;

/// <summary>A started session: the access token and the user it belongs to.</summary>
public sealed record SessionDto
{
	/// <summary>Access token, to send as <c>Authorization: Bearer {Token}</c>.</summary>
	public required string Token { get; init; }

	/// <summary>When the token expires, in UTC.</summary>
	public DateTime ExpiresAt { get; init; }

	/// <summary>The authenticated user, without the password.</summary>
	public required UserProfileDto User { get; init; }

	/// <summary>Token for the cookie of a kept session. Never in the response body.</summary>
	[JsonIgnore]
	public RememberedTokenDto? Remembered { get; init; }
}
