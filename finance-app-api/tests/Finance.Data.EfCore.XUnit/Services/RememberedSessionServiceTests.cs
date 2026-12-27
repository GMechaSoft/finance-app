using Finance.Data.EfCore.Repositories;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.XUnit.Services;

/// <summary>Kept sessions over the real EF repository (InMemory provider): rotation, reuse, expiry and races.</summary>
public sealed class RememberedSessionServiceTests
{
	private static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

	private sealed class TestContext : MainEfContext<TestContext>
	{
		public TestContext(string database)
			: base(new DbContextOptionsBuilder<TestContext>().UseInMemoryDatabase(database).Options)
		{
		}
	}

	private sealed class NullLoggerService : ILoggerService
	{
		public void LogInformation(string message) { }
		public void LogWarning(string message) { }
		public void LogError(string message, Exception? ex = null) { }
		public void LogCritical(string message, Exception? ex = null) { }
	}

	/// <summary>Predictable secrets; the real provider is tested on its own.</summary>
	private sealed class FakeSecrets : ISecretProvider
	{
		private int _created;

		public string Create() => $"secret{++_created}";
		public string Hash(string secret) => ("h:" + secret).PadRight(ISecretProvider.HashLength, '-');
	}

	private sealed class Policy : ISessionPolicy
	{
		public TimeSpan Lifetime => RememberedSessionServiceTests.Lifetime;
	}

	private readonly string _database = Guid.NewGuid().ToString();
	private readonly TestClock _clock = new();
	private readonly FakeSecrets _secrets = new();
	private readonly Guid _userId;

	public RememberedSessionServiceTests()
	{
		using TestContext context = new(_database);
		var user = new UserEntity { Name = "Ana", UserName = "ana", Email = "ana@example.com", Password = "hash", IsActive = true };
		context.Add(user);
		context.SaveChanges();
		_userId = user.Id;
	}

	/// <summary>One request: its own context, as in the API.</summary>
	private async Task<T> Request<T>(Func<RememberedSessionService, Task<T>> action)
	{
		await using TestContext context = new(_database);
		var clock = new Lazy<IDateTimeProvider>(() => _clock);
		var service = new RememberedSessionService(new RememberedSessionRepository(context, clock),
			new UserRepository(context, clock), _secrets, new Policy(), _clock, new NullLoggerService());
		return await action(service);
	}

	private Task<SessionTicket> Start() => Request(s => s.StartAsync(_userId));

	private Task<RenewedSession> Renew(string? token) => Request(s => s.RenewAsync(token));

	private Task<bool> End(string? token) => Request(async s => { await s.EndAsync(token); return true; });

	private void Wait(TimeSpan time) => _clock.UtcNow = _clock.UtcNow.Add(time);

	private int Sessions()
	{
		using TestContext context = new(_database);
		return context.Set<RememberedSessionEntity>().Count();
	}

	[Fact]
	public async Task RenewAsync_WhenTokenIsCurrent_ShouldReplaceItAndKeepTheEnd()
	{
		// Arrange
		SessionTicket first = await Start();
		Wait(TimeSpan.FromDays(1));

		// Act
		RenewedSession renewed = await Renew(first.Token);

		// Assert
		Assert.NotNull(renewed.Ticket);
		Assert.NotEqual(first.Token, renewed.Ticket.Token);
		Assert.Equal(first.ExpiresAt, renewed.Ticket.ExpiresAt);
		Assert.Equal(_userId, renewed.User.Id);
	}

	[Fact]
	public async Task RenewAsync_WhenTokenWasJustReplaced_ShouldAcceptItWithoutANewOne()
	{
		SessionTicket first = await Start();
		RenewedSession second = await Renew(first.Token);
		Wait(RememberedSession.PreviousSecretGrace);

		RenewedSession again = await Renew(first.Token);

		Assert.Null(again.Ticket);
		Assert.NotNull((await Renew(second.Ticket!.Token)).Ticket);
	}

	[Fact]
	public async Task RenewAsync_WhenAReplacedTokenComesBackLater_ShouldEndTheSession()
	{
		SessionTicket first = await Start();
		RenewedSession second = await Renew(first.Token);
		Wait(RememberedSession.PreviousSecretGrace + TimeSpan.FromSeconds(1));

		await Assert.ThrowsAsync<UnauthorizedException>(() => Renew(first.Token));

		Assert.Equal(0, Sessions());
		await Assert.ThrowsAsync<UnauthorizedException>(() => Renew(second.Ticket!.Token));
	}

	[Fact]
	public async Task RenewAsync_WhenTheLifetimeIsOver_ShouldThrowHoweverOftenItWasRenewed()
	{
		SessionTicket ticket = await Start();
		Wait(Lifetime - TimeSpan.FromMinutes(1));
		RenewedSession renewed = await Renew(ticket.Token);
		Wait(TimeSpan.FromMinutes(1));

		await Assert.ThrowsAsync<UnauthorizedException>(() => Renew(renewed.Ticket!.Token));
		Assert.Equal(0, Sessions());
	}

	[Fact]
	public async Task RenewAsync_WhenTheUserIsInactive_ShouldEndTheSession()
	{
		SessionTicket ticket = await Start();
		await using (TestContext context = new(_database))
		{
			UserEntity user = await context.Set<UserEntity>().SingleAsync();
			user.IsActive = false;
			await context.SaveChangesAsync();
		}

		await Assert.ThrowsAsync<UnauthorizedException>(() => Renew(ticket.Token));
		Assert.Equal(0, Sessions());
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("garbage")]
	[InlineData("not-a-guid.secret")]
	[InlineData("00000000000000000000000000000001.secret")]
	public async Task RenewAsync_WhenTokenMatchesNoSession_ShouldThrow(string? token)
	{
		await Start();

		await Assert.ThrowsAsync<UnauthorizedException>(() => Renew(token));
		Assert.Equal(1, Sessions());
	}

	[Fact]
	public async Task TryRenewAsync_WhenAnotherRequestRenewedFirst_ShouldNotOverwriteIt()
	{
		// Arrange: two requests read the same session before either stores it.
		SessionTicket ticket = await Start();
		Guid id = Guid.Parse(ticket.Token.Split('.')[0]);
		var clock = new Lazy<IDateTimeProvider>(() => _clock);
		await using TestContext oneContext = new(_database);
		await using TestContext otherContext = new(_database);
		var one = new RememberedSessionRepository(oneContext, clock);
		var other = new RememberedSessionRepository(otherContext, clock);
		RememberedSession mine = (await one.GetByIdAsync(id))!;
		RememberedSession theirs = (await other.GetByIdAsync(id))!;
		mine.Renew(_secrets.Hash("mine"), _clock.UtcNow);
		theirs.Renew(_secrets.Hash("theirs"), _clock.UtcNow);

		// Act & Assert
		Assert.True(await one.TryRenewAsync(mine));
		Assert.False(await other.TryRenewAsync(theirs));
		Assert.NotNull((await Renew($"{id:N}.mine")).Ticket);
	}

	[Fact]
	public async Task EndAsync_WhenTokenIsValid_ShouldRemoveTheSession()
	{
		SessionTicket ticket = await Start();

		await End(ticket.Token);

		Assert.Equal(0, Sessions());
		await Assert.ThrowsAsync<UnauthorizedException>(() => Renew(ticket.Token));
	}

	[Fact]
	public async Task EndAsync_WhenTheSecretIsWrong_ShouldKeepTheSession()
	{
		SessionTicket ticket = await Start();

		await End(ticket.Token.Split('.')[0] + ".guess");
		await End(null);

		Assert.Equal(1, Sessions());
	}

	[Fact]
	public async Task StartAsync_WhenOldSessionsHaveEnded_ShouldDeleteThem()
	{
		await Start();
		Wait(Lifetime);

		await Start();

		Assert.Equal(1, Sessions());
	}
}
