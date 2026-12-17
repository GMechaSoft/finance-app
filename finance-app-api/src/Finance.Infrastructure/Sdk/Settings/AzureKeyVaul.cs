using Finance.Infrastructure.Sdk.Exceptions;

namespace Finance.Infrastructure.Sdk.Settings
{
	internal class AzureKeyVaul
	{
		public string? AksAgentPoolClientId { get; private set; }
		public string? KeyVaultName { get; private set; }
		public string? Uri { get; private set; }

		public void ValidateAnyUndefinedAndThrow()
		{
			if (new[] { AksAgentPoolClientId, KeyVaultName, Uri }.Any(string.IsNullOrWhiteSpace))
			{
				throw new ConfigurationException("The Azure Key Vault URI is not configured correctly");
			}
		}
	}
}