namespace Finance.Domain.Sdk.Ports.Providers
{
	/// <summary>
	/// Issues the access token that identifies a user in later requests.
	/// </summary>
	public interface ITokenProvider
	{
		/// <summary>
		/// Creates a signed access token for a user.
		/// </summary>
		/// <param name="userId">The user id; it becomes the token subject.</param>
		/// <param name="userName">The user name.</param>
		/// <returns>The token and the moment it expires (UTC).</returns>
		AccessToken CreateToken(Guid userId, string userName);
	}

	/// <summary>
	/// A signed access token.
	/// </summary>
	/// <param name="Token">The encoded token, to send as <c>Authorization: Bearer</c>.</param>
	/// <param name="ExpiresAt">When it stops being valid, in UTC.</param>
	public sealed record AccessToken(string Token, DateTime ExpiresAt);
}
