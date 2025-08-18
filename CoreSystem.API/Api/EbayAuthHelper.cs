using System.Security.Policy;
using System.Web;

namespace CoreSystem.API.Api
{
    /// <summary>
    /// Helper class for eBay OAuth2 authentication flows.
    /// </summary>
    public static class EbayAuthHelper
    {
        // eBay API authorization endpoints
        private const string ProductionAuthUrl = "https://auth.ebay.com/oauth2/authorize";
        private const string SandboxAuthUrl = "https://auth.sandbox.ebay.com/oauth2/authorize";

        // Available scopes for eBay API authorization
        public static class Scopes
        {
            // Most common scopes needed for this integration
            public const string SellInventory = "https://api.ebay.com/oauth/api_scope/sell.inventory";
            public const string SellFulfillment = "https://api.ebay.com/oauth/api_scope/sell.fulfillment";
            public const string SellMarketing = "https://api.ebay.com/oauth/api_scope/sell.marketing";

            // Return all required scopes for the eBay integration
            public static string[] GetRequiredScopes()
            {
                return new string[]
                {
                    SellInventory,
                    SellFulfillment,
                    SellMarketing
                };
            }
        }

        /// <summary>
        /// Generates the authorization URL that users need to visit to grant permission.
        /// </summary>
        /// <param name="clientId">The eBay application client ID.</param>
        /// <param name="redirectUri">The registered redirect URI for the application.</param>
        /// <param name="scopes">The permission scopes to request. If null, default required scopes are used.</param>
        /// <param name="useSandbox">Whether to use the eBay Sandbox environment.</param>
        /// <returns>The authorization URL to redirect the user to.</returns>
        public static string GetAuthorizationUrl(
            string clientId,
            string redirectUri,
            string[] scopes = null,
            bool useSandbox = false)
        {
            if (string.IsNullOrEmpty(clientId))
                throw new ArgumentNullException(nameof(clientId));

            if (string.IsNullOrEmpty(redirectUri))
                throw new ArgumentNullException(nameof(redirectUri));

            // Use default scopes if none provided
            if (scopes == null || scopes.Length == 0)
            {
                scopes = Scopes.GetRequiredScopes();
            }

            // Build the query parameters
            var queryParams = new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "redirect_uri", redirectUri },
                { "response_type", "code" },
                { "scope", string.Join(" ", scopes) },
                { "prompt", "login" } // Force login even if user is already logged in
            };

            // Build the URL
            var uriBuilder = new UriBuilder(useSandbox ? SandboxAuthUrl : ProductionAuthUrl);
            var query = HttpUtility.ParseQueryString(string.Empty);

            foreach (var param in queryParams)
            {
                query[param.Key] = param.Value;
            }

            uriBuilder.Query = query.ToString();
            return uriBuilder.ToString();
        }

        /// <summary>
        /// Extracts the authorization code from a redirect URI after successful authorization.
        /// </summary>
        /// <param name="redirectUrl">The full URL the user was redirected to.</param>
        /// <returns>The authorization code or null if not found.</returns>
        public static string ExtractAuthorizationCode(string url)
        {
            try
            {
                if (string.IsNullOrEmpty(url))
                    return null;

                // For ThirdPartyAuthSucessFailure URLs
                if (url.Contains("ThirdPartyAuthSucessFailure") && url.Contains("isAuthSuccessful=true"))
                {
                    int codeIndex = url.IndexOf("code=");
                    if (codeIndex >= 0)
                    {
                        codeIndex += 5; // Skip "code="
                        int endIndex = url.IndexOf("&", codeIndex);
                        if (endIndex < 0) endIndex = url.Length;

                        string encodedCode = url.Substring(codeIndex, endIndex - codeIndex);
                        return HttpUtility.UrlDecode(encodedCode);
                    }
                }

                // Standard URL parsing (fallback)
                Uri uri;
                if (Uri.TryCreate(url, UriKind.Absolute, out uri))
                {
                    var query = HttpUtility.ParseQueryString(uri.Query);
                    return query["code"];
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting authorization code: {ex.Message}");
                return null;
            }
        }
    }
}