using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace IMJF.Utility
{
    public static class KeyVaultClient
    {
        public static async Task<string> GetSecret(string keyVaultName, string secretName)
        {
            try
            {
                var kvUri = $"https://{keyVaultName}.vault.azure.net";
                var client = new SecretClient(new Uri(kvUri), new DefaultAzureCredential());
                var secret = await client.GetSecretAsync(secretName);
                return secret.Value.Value.ToString();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null!;
            }
        }
    }
}
