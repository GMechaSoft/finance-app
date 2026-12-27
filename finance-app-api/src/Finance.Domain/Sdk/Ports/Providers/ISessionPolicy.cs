namespace Finance.Domain.Sdk.Ports.Providers
{
	/// <summary>Limits of the sessions that a browser keeps.</summary>
	public interface ISessionPolicy
	{
		/// <summary>How long a session lasts from the sign in, however often it is renewed.</summary>
		TimeSpan Lifetime { get; }
	}
}
