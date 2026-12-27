using MediatR;

namespace Finance.Application.Features.Users;

/// <summary>Checks the credentials of a user and issues an access token.</summary>
public sealed record SignInCommand : IRequest<SessionDto>
{
	/// <summary>User name or email, in any case.</summary>
	public string? Identifier { get; init; }

	/// <summary>The plaintext password.</summary>
	public string? Password { get; init; }

	/// <summary>Whether the browser keeps the session after it is closed.</summary>
	public bool? RememberMe { get; init; }
}
