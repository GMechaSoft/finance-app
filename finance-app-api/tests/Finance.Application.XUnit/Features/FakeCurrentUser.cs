using Finance.Domain.Sdk.Ports.Providers;

namespace Finance.Application.XUnit.Features;

/// <summary>A fixed authenticated user.</summary>
internal sealed class FakeCurrentUser : ICurrentUserProvider
{
	public Guid UserId { get; } = Guid.NewGuid();
}
