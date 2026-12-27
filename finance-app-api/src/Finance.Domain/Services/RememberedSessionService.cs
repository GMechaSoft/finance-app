using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Attributes;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IRememberedSessionService"/>
	[Service]
	public sealed class RememberedSessionService : Service, IRememberedSessionService
	{
		/// <summary>Between the id of the session and its secret, in a token.</summary>
		private const char SEPARATOR = '.';

		private readonly IRememberedSessionRepository _sessionRepository;
		private readonly IUserRepository _userRepository;
		private readonly ISecretProvider _secrets;
		private readonly ISessionPolicy _policy;
		private readonly IDateTimeProvider _clock;

		/// <summary>Creates the service.</summary>
		public RememberedSessionService(IRememberedSessionRepository sessionRepository, IUserRepository userRepository,
			ISecretProvider secrets, ISessionPolicy policy, IDateTimeProvider clock, ILoggerService logger)
			: base(logger)
		{
			_sessionRepository = sessionRepository;
			_userRepository = userRepository;
			_secrets = secrets;
			_policy = policy;
			_clock = clock;
		}

		/// <inheritdoc />
		public async Task<SessionTicket> StartAsync(Guid userId, CancellationToken cancellationToken = default)
		{
			DateTime now = _clock.UtcNow;
			await _sessionRepository.DeleteExpiredAsync(userId, now, cancellationToken);

			string secret = _secrets.Create();
			RememberedSession session = await _sessionRepository.SaveAsync(
				new RememberedSession(userId, _secrets.Hash(secret), now, _policy.Lifetime), cancellationToken);
			await _sessionRepository.SaveChangesAsync(cancellationToken);
			return Ticket(session, secret);
		}

		/// <inheritdoc />
		public async Task<RenewedSession> RenewAsync(string? token, CancellationToken cancellationToken = default)
		{
			DateTime now = _clock.UtcNow;
			(RememberedSession session, string hash) = await FindAsync(token, cancellationToken) ?? throw Expired();

			User? user = await _userRepository.GetByIdAsync(session.UserId, cancellationToken);
			bool current = session.SecretHash == hash;
			bool justReplaced = session.IsJustReplaced(hash, now);
			if (!current && !justReplaced)
				Logger.LogWarning($"A replaced token of the session {session.Id} was presented again: the session ends.");

			if (user is null || !user.IsActive || session.IsExpired(now) || (!current && !justReplaced))
			{
				await EndByIdAsync(session.Id, cancellationToken);
				throw Expired();
			}

			if (justReplaced) return new RenewedSession(user, Ticket: null);

			string secret = _secrets.Create();
			session.Renew(_secrets.Hash(secret), now);
			bool renewed = await _sessionRepository.TryRenewAsync(session, cancellationToken);
			return new RenewedSession(user, renewed ? Ticket(session, secret) : null);
		}

		/// <inheritdoc />
		public async Task EndAsync(string? token, CancellationToken cancellationToken = default)
		{
			if (await FindAsync(token, cancellationToken) is not (RememberedSession session, string hash)) return;
			if (session.SecretHash != hash && !session.IsJustReplaced(hash, _clock.UtcNow)) return;

			await EndByIdAsync(session.Id, cancellationToken);
		}

		private async Task<(RememberedSession Session, string Hash)?> FindAsync(string? token, CancellationToken cancellationToken)
		{
			string[] parts = token?.Split(SEPARATOR) ?? [];
			if (parts.Length != 2 || !Guid.TryParse(parts[0], out Guid id) || string.IsNullOrWhiteSpace(parts[1])) return null;

			RememberedSession? session = await _sessionRepository.GetByIdAsync(id, cancellationToken);
			return session is null ? null : (session, _secrets.Hash(parts[1]));
		}

		private async Task EndByIdAsync(Guid id, CancellationToken cancellationToken)
		{
			await _sessionRepository.DeleteByIdAsync(id, cancellationToken);
			await _sessionRepository.SaveChangesAsync(cancellationToken);
		}

		private static SessionTicket Ticket(RememberedSession session, string secret)
			=> new($"{session.Id:N}{SEPARATOR}{secret}", session.ExpiresAt);

		private static UnauthorizedException Expired() => new(ValidationMessages.SessionExpired);
	}
}
