using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoreSystem.API.Api
{
    /// <summary>
    /// Client for interacting with eBay API, handling authentication and API requests.
    /// </summary>
    public class EbayApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private string _accessToken;
        private DateTime _accessTokenExpiry;
        private string _refreshToken;
        private readonly string _redirectUri;

        // API Endpoints
        private const string TokenUrl = "https://api.ebay.com/identity/v1/oauth2/token";
        private const string InventoryBaseUrl = "https://api.ebay.com/sell/inventory/v1";
        private const string FulfillmentBaseUrl = "https://api.ebay.com/sell/fulfillment/v1";

        // Token cache duration - default to slightly less than actual expiry to be safe
        private const int TokenExpiryBuffer = 60; // seconds

        public EbayApiClient(string clientId, string clientSecret, string redirectUri = null, string refreshToken = null)
        {
            _clientId = clientId ?? throw new ArgumentNullException(nameof(clientId));
            _clientSecret = clientSecret ?? throw new ArgumentNullException(nameof(clientSecret));
            _refreshToken = refreshToken;
            _redirectUri = redirectUri ?? "Armia_Nasr-ArmiaNas-Triple-dnpzy"; // Default value
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(60); // Set timeout to 60 seconds
        }

        /// <summary>
        /// Tests the API connection by attempting to refresh the token.
        /// </summary>
        /// <returns>True if connection successful, otherwise false.</returns>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(_refreshToken))
                {
                    return false;
                }

                await EnsureValidTokenAsync();
                return !string.IsNullOrEmpty(_accessToken);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Initializes authorization using the Authorization Code flow.
        /// This method should be called after receiving the authorization code from user browser login.
        /// </summary>
        /// <param name="authorizationCode">The authorization code received from eBay.</param>
        /// <returns>The refresh token that should be stored for future use.</returns>
        public async Task<string> InitializeAuthorizationAsync(string authorizationCode)
        {
            try
            {
                Console.WriteLine("Starting token request with code: " + authorizationCode);

                var tokenRequest = new Dictionary<string, string>
                {
                    { "grant_type", "authorization_code" },
                    { "code", authorizationCode },
                    { "redirect_uri", _redirectUri  } // Use your RuName
                };

                Console.WriteLine("Sending token request...");
                var response = await RequestTokenAsync(tokenRequest);
                Console.WriteLine("Token response received!");

                _accessToken = response.AccessToken;
                _refreshToken = response.RefreshToken;
                _accessTokenExpiry = DateTime.UtcNow.AddSeconds(response.ExpiresIn - TokenExpiryBuffer);

                return _refreshToken;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Authorization error: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");

                throw; // Rethrow so caller can handle it
            }
        }

        /// <summary>
        /// Sets the refresh token for an existing configuration.
        /// </summary>
        /// <param name="refreshToken">The refresh token to use.</param>
        public void SetRefreshToken(string refreshToken)
        {
            _refreshToken = refreshToken;
        }

        /// <summary>
        /// Creates a new inventory item (product) on eBay.
        /// </summary>
        /// <param name="inventoryItem">The inventory item to create.</param>
        /// <returns>True if successful.</returns>
        public async Task<bool> CreateInventoryItemAsync(object inventoryItem, string sku)
        {
            await EnsureValidTokenAsync();

            var response = await SendApiRequestAsync(
                HttpMethod.Put,
                $"{InventoryBaseUrl}/inventory_item/{sku}",
                inventoryItem);

            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Retrieves an inventory item (product) from eBay by SKU.
        /// </summary>
        /// <param name="sku">The SKU of the item to retrieve.</param>
        /// <returns>The inventory item data as a string.</returns>
        public async Task<string> GetInventoryItemAsync(string sku)
        {
            await EnsureValidTokenAsync();

            var response = await SendApiRequestAsync(
                HttpMethod.Get,
                $"{InventoryBaseUrl}/inventory_item/{sku}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            throw new Exception($"Failed to retrieve inventory item: {response.StatusCode}");
        }

        /// <summary>
        /// Updates an existing inventory item on eBay.
        /// </summary>
        /// <param name="sku">The SKU of the item to update.</param>
        /// <param name="inventoryItem">The updated inventory item data.</param>
        /// <returns>True if successful.</returns>
        public async Task<bool> UpdateInventoryItemAsync(string sku, object inventoryItem)
        {
            await EnsureValidTokenAsync();

            var response = await SendApiRequestAsync(
                HttpMethod.Put,
                $"{InventoryBaseUrl}/inventory_item/{sku}",
                inventoryItem);

            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Retrieves orders from eBay.
        /// </summary>
        /// <param name="createdAfter">Optional filter for orders created after this date.</param>
        /// <returns>The API response with order data.</returns>
        public async Task<string> GetOrdersAsync()
        {
            await EnsureValidTokenAsync();

            string url = $"{FulfillmentBaseUrl}/order"; // No filter

            var response = await SendApiRequestAsync(HttpMethod.Get, url);

            if (response.IsSuccessStatusCode)
            {
                string result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(result) || !result.Contains("orderId"))
                {
                    Console.WriteLine("✅ API call succeeded but returned no orders.");
                }
                else
                {
                    Console.WriteLine("📦 Orders response:");
                    Console.WriteLine(result);
                }

                return result;
            }

            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"❌ Failed to retrieve orders: {response.StatusCode}, {error}");
        }


        /// <summary>
        /// Retrieves a specific order from eBay by its ID.
        /// </summary>
        /// <param name="orderId">The ID of the order to retrieve.</param>
        /// <returns>The order data as a string.</returns>
        public async Task<string> GetOrderAsync(string orderId)
        {
            await EnsureValidTokenAsync();

            var response = await SendApiRequestAsync(
                HttpMethod.Get,
                $"{FulfillmentBaseUrl}/order/{orderId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            throw new Exception($"Failed to retrieve order {orderId}: {response.StatusCode}");
        }

        /// <summary>
        /// Sends shipping fulfillment information to eBay.
        /// </summary>
        /// <param name="orderId">The order ID to update.</param>
        /// <param name="shippingFulfillment">The shipping fulfillment data.</param>
        /// <returns>True if successful.</returns>
        public async Task<bool> SendShippingFulfillmentAsync(string orderId, object shippingFulfillment)
        {
            await EnsureValidTokenAsync();

            var response = await SendApiRequestAsync(
                HttpMethod.Post,
                $"{FulfillmentBaseUrl}/order/{orderId}/shipping_fulfillment",
                shippingFulfillment);

            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Ensures a valid access token is available, refreshing if necessary.
        /// </summary>
        private async Task EnsureValidTokenAsync()
        {
            if (string.IsNullOrEmpty(_accessToken) || DateTime.UtcNow >= _accessTokenExpiry)
            {
                if (string.IsNullOrEmpty(_refreshToken))
                {
                    throw new InvalidOperationException("No refresh token available. Authorization required.");
                }

                await RefreshAccessTokenAsync();
            }
        }

        /// <summary>
        /// Refreshes the access token using the refresh token.
        /// </summary>
        private async Task RefreshAccessTokenAsync()
        {
            var tokenRequest = new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", _refreshToken }
            };

            var response = await RequestTokenAsync(tokenRequest);

            _accessToken = response.AccessToken;
            _accessTokenExpiry = DateTime.UtcNow.AddSeconds(response.ExpiresIn - TokenExpiryBuffer);

            // Some OAuth flows return a new refresh token with each refresh
            if (!string.IsNullOrEmpty(response.RefreshToken))
            {
                _refreshToken = response.RefreshToken;
            }
        }

        /// <summary>
        /// Sends a token request to the eBay OAuth endpoint.
        /// </summary>
        /// <param name="requestData">The token request parameters.</param>
        /// <returns>The parsed token response.</returns>
        private async Task<TokenResponse> RequestTokenAsync(Dictionary<string, string> requestData)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, TokenUrl))
            {
                try
                {
                    // Add Basic authentication header
                    string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                    // Add form content
                    request.Content = new FormUrlEncodedContent(requestData);

                    // Log request details (remove in production)
                    Console.WriteLine($"Request URL: {TokenUrl}");
                    Console.WriteLine($"Request data: {string.Join(", ", requestData.Select(p => $"{p.Key}={p.Value}"))}");

                    // Send request
                    Console.WriteLine("Sending HTTP request...");
                    var response = await _httpClient.SendAsync(request);
                    Console.WriteLine($"Response received: {response.StatusCode}");

                    string content = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Response content: {content}");

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"Token request failed: {response.StatusCode}, {content}");
                    }

                    return JsonSerializer.Deserialize<TokenResponse>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                catch (TaskCanceledException)
                {
                    throw new Exception("Token request timed out. Please check your network connection and try again.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception in RequestTokenAsync: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Sends an API request to eBay with the proper headers and authentication.
        /// </summary>
        /// <param name="method">The HTTP method to use.</param>
        /// <param name="url">The API endpoint URL.</param>
        /// <param name="body">Optional request body for POST/PUT requests.</param>
        /// <returns>The HTTP response.</returns>
        private async Task<HttpResponseMessage> SendApiRequestAsync(HttpMethod method, string url, object body = null)
        {
            using (var request = new HttpRequestMessage(method, url))
            {
                try
                {
                    // Add OAuth Bearer token
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

                    // Add eBay standard headers
                    request.Headers.Add("X-EBAY-C-MARKETPLACE-ID", "EBAY_US"); // Default to US marketplace
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    // Add content if needed
                    if (body != null && (method == HttpMethod.Post || method == HttpMethod.Put))
                    {
                        string jsonContent = JsonSerializer.Serialize(body, new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                        });

                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        // Set Content-Language as a content header, not a request header
                        content.Headers.ContentLanguage.Add("en-US");

                        request.Content = content;
                    }

                    // Send request
                    var response = await _httpClient.SendAsync(request);

                    if (!response.IsSuccessStatusCode)
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error response: {errorContent}");
                    }

                    return response;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"API request error: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Model for OAuth token responses.
        /// </summary>
        private class TokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }
            [JsonPropertyName("refresh_token")]
            public string RefreshToken { get; set; }
            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }
            [JsonPropertyName("token_type")]
            public string TokenType { get; set; }
        }


        private async Task<string> GetAsync(string url)
        {
            await EnsureValidTokenAsync();

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            //request.Headers.Add("X-EBAY-C-MARKETPLACE-ID", "EBAY_DE"); // Adjust for your marketplace
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"❌ eBay API GET failed: {response.StatusCode}\n{content}");
                throw new Exception($"Failed GET request to {url}: {response.StatusCode}");
            }

            return content;
        }

        public async Task<string> GetInventoryItemsAsync()
        {
            string url = $"{InventoryBaseUrl}/inventory_item";

            // Optional: handle pagination here if you want more than the default 100 items

            return await GetAsync(url);
        }

        //public async Task<string> GetOrdersAsync()
        //{
        //    string url = $"{FulfillmentBaseUrl}/order";

        //    // Optional: handle pagination here if you want more than the default 100 items

        //    return await GetAsync(url);
        //}
    }
}