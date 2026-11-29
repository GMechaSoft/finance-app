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
				throw new ConfigurationException("La URI de azure key vault no está correctamente configurada");
			}
		}
	}
}