using CoreSystem.Shared.Config;
using System.Net.Http;
using System.Text.Json;
using System.Web;

namespace OdooIntegrationMiddleware.Api
{
    /// <summary>
    /// Helper class for marketplace authorization.
    /// </summary>
    public static class MarketplaceAuthHelper
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// Gets the authorization URL for the specific marketplace.
        /// </summary>
        public static string GetAuthorizationUrl(CoreSystem.Shared.Config.MarketplaceType marketplaceType, string clientId, string redirectUri, string state = null, bool useSandbox = false)
        {
            switch (marketplaceType)
            {
                case CoreSystem.Shared.Config.MarketplaceType.Ebay:
                    return GetEbayAuthorizationUrl(MarketplaceAuthSettings.Ebay.ClientId, MarketplaceAuthSettings.Ebay.RedirectUri, state, useSandbox);
                case CoreSystem.Shared.Config.MarketplaceType.Otto:
                    return null;
                default:
                    throw new NotSupportedException($"Unsupported marketplace type: {marketplaceType}");
            }
        }


        /// <summary>
        /// Gets the authorization URL for eBay.
        /// </summary>
        private static string GetEbayAuthorizationUrl(string clientId, string redirectUri, string state = null, bool useSandbox = false)
        {
            string baseUrl = useSandbox
                ? "https://auth.sandbox.ebay.com/oauth2/authorize"
                : "https://auth.ebay.com/oauth2/authorize";

            string scope = MarketplaceAuthSettings.Ebay.Scope;

            var queryParams = new System.Collections.Specialized.NameValueCollection
            {
                { "client_id", clientId },
                { "response_type", "code" },
                { "redirect_uri", redirectUri },
                { "scope", scope }
            };

            if (!string.IsNullOrEmpty(state))
            {
                queryParams.Add("state", state);
            }

            string queryString = string.Join("&", Array.ConvertAll(
                queryParams.AllKeys,
                key => $"{HttpUtility.UrlEncode(key)}={HttpUtility.UrlEncode(queryParams[key])}"
            ));

            return $"{baseUrl}?{queryString}";
        }

        /// <summary>
        /// Extracts the authorization code from a URL (for eBay).
        /// </summary>
        public static string ExtractAuthorizationCode(string url)
        {
            try
            {
                if (string.IsNullOrEmpty(url))
                    return null;

                Console.WriteLine($"Attempting to extract code from URL: {url}");

                // Check for patterns in the URL that might contain the code

                // First check: normal query parameter
                Uri uri;
                if (Uri.TryCreate(url, UriKind.Absolute, out uri))
                {
                    // Check query string
                    var query = HttpUtility.ParseQueryString(uri.Query);
                    if (query["code"] != null)
                        return query["code"];

                    // Check for code in fragment
                    if (!string.IsNullOrEmpty(uri.Fragment))
                    {
                        var fragmentParams = HttpUtility.ParseQueryString(uri.Fragment.TrimStart('#'));
                        if (fragmentParams["code"] != null)
                            return fragmentParams["code"];
                    }
                }

                // eBay specific patterns
                if (url.Contains("ebay.com"))
                {
                    // Second check: eBay might redirect with the code in a specific format
                    // Look for patterns like v^1.1#i^1#f^0#p^3#r^1#I^3#t^...
                    int codeIndex = url.IndexOf("v%5E1.1%23i");
                    if (codeIndex >= 0)
                    {
                        // Try to extract the full code pattern
                        int endIndex = url.IndexOf("&", codeIndex);
                        if (endIndex < 0) endIndex = url.Length;

                        string encodedCode = url.Substring(codeIndex, endIndex - codeIndex);
                        return HttpUtility.UrlDecode(encodedCode);
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting authorization code: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Gets Otto OAuth token using client credentials
        /// </summary>
        public static async Task<string> GetOttoAccessTokenAsync(string clientId, string clientSecret, bool useSandbox = false)
        {
            string baseUrl = useSandbox ? "https://sandbox.api.otto.market" : "https://api.otto.market";
            var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/oauth2/token");

            // Use client credentials flow for Otto
            var payload = new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = MarketplaceAuthSettings.Otto.ClientId,
                ["client_secret"] = MarketplaceAuthSettings.Otto.ClientSecret,
                ["scope"] = "developer"
            };

            request.Content = new FormUrlEncodedContent(payload);
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            if (!response.IsSuccessStatusCode)
            {
                if (doc.RootElement.TryGetProperty("error", out var errorProp))
                {
                    var error = errorProp.GetString();
                    var description = doc.RootElement.GetProperty("error_description").GetString();
                    throw new Exception($"OAuth Error: {error} - {description}");
                }
                throw new Exception($"Unexpected error: {json}");
            }

            return doc.RootElement.GetProperty("access_token").GetString();
        }

        /// <summary>
        /// Gets Otto OAuth token using authorization code
        /// </summary>
        public static async Task<string> GetOttoAccessTokenWithAuthCodeAsync(string clientId, string clientSecret, string authCode, string redirectUri, bool useSandbox = false)
        {
            string baseUrl = useSandbox ? "https://sandbox.api.otto.market" : "https://api.otto.market";
            var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/oauth2/token");

            // Use authorization code flow for Otto
            var payload = new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["client_id"] = MarketplaceAuthSettings.Otto.ClientId,
                ["client_secret"] = MarketplaceAuthSettings.Otto.ClientSecret,
                ["code"] = authCode,
                ["redirect_uri"] = MarketplaceAuthSettings.Otto.RedirectUri
            };

            request.Content = new FormUrlEncodedContent(payload);
            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            if (!response.IsSuccessStatusCode)
            {
                if (doc.RootElement.TryGetProperty("error", out var errorProp))
                {
                    var error = errorProp.GetString();
                    var description = doc.RootElement.GetProperty("error_description").GetString();
                    throw new Exception($"OAuth Error: {error} - {description}");
                }
                throw new Exception($"Unexpected error: {json}");
            }

            return doc.RootElement.GetProperty("access_token").GetString();
        }
    }
}