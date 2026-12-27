using Finance.Domain.Models;

namespace Finance.Domain.Ports.Services
{
	/// <summary>What a browser must keep: the token and when it stops working.</summary>
	public sealed record SessionTicket(string Token, DateTime ExpiresAt);

	/// <summary>Result of renewing a session.</summary>
	/// <param name="User">Who the session belongs to.</param>
	/// <param name="Ticket">
	/// The new token, or <c>null</c> when another request renewed the session a moment ago: the browser already has it.
	/// </param>
	public sealed record RenewedSession(User User, SessionTicket? Ticket);

	/// <summary>Sessions that a browser keeps (ADR-0024).</summary>
	public interface IRememberedSessionService
	{
		/// <summary>Starts a session for a user who has just signed in.</summary>
		Task<SessionTicket> StartAsync(Guid userId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Exchanges the token for a new one. Throws when it does not match a live session; a token that was already
		/// replaced ends the session, because somebody else may have it.
		/// </summary>
		Task<RenewedSession> RenewAsync(string? token, CancellationToken cancellationToken = default);

		/// <summary>Ends the session of the token. Does nothing without one.</summary>
		Task EndAsync(string? token, CancellationToken cancellationToken = default);
	}
}
