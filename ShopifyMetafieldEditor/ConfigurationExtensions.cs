using System;
using Azure.Identity;
using Microsoft.Extensions.Configuration;

namespace ShopifyMetaFieldEditor
{
    public static class ConfigurationExtensions
    {
        public static IConfigurationBuilder AddAzureKeyVaultWithManagedServiceIdentity(
            this IConfigurationBuilder builder, string vault)
        {
            return builder.AddAzureKeyVault(new Uri(vault), new DefaultAzureCredential());
        }
    }
}
