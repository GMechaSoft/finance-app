namespace Finance.Domain.Ports.Providers
{
	public interface IHasherProvider
	{
		string ToSha256(string password);
	}
}
