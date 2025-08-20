using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class InvoicesServices
    {
        private readonly HttpClient _httpClient;
        string _url;
        string _username;
        string _pass; // Default username, can be changed
        string _dbName; // Default database name, can be changed

        public InvoicesServices(HttpClient httpClient, string username, string passward, string dbName, string url)
        {
            _httpClient = httpClient;
            _username = username;
            _pass = passward;
            _dbName = dbName; // Initialize the database name
            _url = url;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            var loginUrl = $"{_url}/api/login";

            var request = new HttpRequestMessage(HttpMethod.Get, loginUrl);

            request.Headers.Add("db", _dbName);
            request.Headers.Add("login", _username);
            request.Headers.Add("password", _pass);
            // ❌ Don't set "Content-Type" on headers for GET, it's invalid here

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Login failed: {response.StatusCode}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(responseBody);

            return loginResponse?.AccessToken;
        }


        public async Task<InvoiceData> GetInvoiceAsync(int orderId)
        {
            var token = await GetAccessTokenAsync();
            var invoiceUrl = $"{_url}/api/invoices?order_id={orderId}";

            // Add authorization header
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

            var response = await _httpClient.GetAsync(invoiceUrl);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to retrieve invoice: {response.StatusCode}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var invoices = JsonConvert.DeserializeObject<List<InvoiceData>>(responseBody);

            return invoices.FirstOrDefault();
        }

        public class InvoiceData
        {
            public int InvoiceId { get; set; }
            public string Ref { get; set; }
            public string Partner { get; set; }
            [JsonProperty("pdf_base64")]
            public string PdfBase64 { get; set; }
        }

        public class LoginResponse
        {
            [JsonProperty("uid")]
            public int Uid { get; set; }

            [JsonProperty("partner_name")]
            public string PartnerName { get; set; }

            [JsonProperty("access_token")]
            public string AccessToken { get; set; }

            [JsonProperty("token_expiry_date")]
            public string TokenExpiryDate { get; set; }
        }


    }
}
