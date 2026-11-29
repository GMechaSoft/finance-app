namespace Finance.Domain.Sdk.Ports.Providers
{
	public interface IHasherProvider
	{
		string ToSha256(string password);
	}
}
