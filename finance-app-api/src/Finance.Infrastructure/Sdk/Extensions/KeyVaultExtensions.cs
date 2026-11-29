//using Azure.Extensions.AspNetCore.Configuration.Secrets;
//using Azure.Identity;
//using Azure.Security.KeyVault.Secrets;
//using Finance.Application.Settings;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;

//namespace Finance.Infrastructure.Sdk.Extensions;

//public static class KeyVaultExtensions
//{
//    public static IConfigurationBuilder AddAzureKeyVaultConfiguration(this IConfigurationBuilder builder)
//    {
//        var azureKeyVaul = new AzureKeyVaul();
//        builder.Build().GetSection(nameof(AzureKeyVaul)).Bind(azureKeyVaul, r => r.BindNonPublicProperties = true);
//        azureKeyVaul.ValidateAnyUndefinedAndThrow();

//        var fullUri = string.Format(azureKeyVaul.Uri!, azureKeyVaul.KeyVaultName);

//        DefaultAzureCredentialOptions tokenOptions = new()
//        {
//            ManagedIdentityClientId = azureKeyVaul.AksAgentPoolClientId
//        };

//        SecretClient client = new(
//            new Uri(fullUri),
//            new DefaultAzureCredential(tokenOptions)
//        );

//        builder.AddAzureKeyVault(client, new KeyVaultSecretManager());
//        return builder;
//    }
//}
