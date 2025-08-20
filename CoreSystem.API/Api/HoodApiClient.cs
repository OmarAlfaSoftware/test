
using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CoreSystem.API.Api
{
    public class HoodApiClient
    {
        private readonly string _username;
        private readonly string _password;
        private readonly string _endpoint;

        public HoodApiClient(string username, string password, string endpoint)
        {
            _username = username ?? throw new ArgumentNullException(nameof(username));
            _password = password ?? throw new ArgumentNullException(nameof(password));
            _endpoint = endpoint ?? throw new ArgumentNullException(nameof(endpoint));
        }

        private string CalculateMD5Hash(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }


        public async Task<string> GetItemList(string itemStatus = "running", int startAt = 1, int groupSize = 50)
        {
            string hashedPassword = CalculateMD5Hash(_password); // MD5 of the interface password

            string xml = $@"
<hood>
  <api version='2.0.1' user='{_username}'>
    <accountName>{_username}</accountName>
    <accountPass>{hashedPassword}</accountPass>
    <function>itemList</function>
    <params>
      <itemStatus>{itemStatus}</itemStatus>
      <startAt>{startAt}</startAt>
      <groupSize>{groupSize}</groupSize>
    </params>
  </api>
</hood>";

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/xml"));

            var content = new StringContent(xml, Encoding.UTF8, "text/xml");
            Console.WriteLine("✅ FINAL XML:\n" + xml);

            var response = await client.PostAsync(_endpoint, content);
            string responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine("📥 Response:\n" + responseBody);
            response.EnsureSuccessStatusCode();

            return responseBody;
        }







        // ✅ ORDERS
        //        public async Task<List<OrderHoodDto>> GetOrdersAsync(DateTime startDate, DateTime endDate)
        //        {
        //            string requestXml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
        //<hood>
        //  <api user=""{_username}"" password=""{_password}"">
        //    <function>orderList</function>
        //    <dateRange>
        //      <startDate>{startDate:MM/dd/yyyy}</startDate>
        //      <endDate>{endDate:MM/dd/yyyy}</endDate>
        //    </dateRange>
        //  </api>
        //</hood>";

        //            var xmlResponse = await SendXmlRequestAsync(requestXml);
        //            var orders = new List<OrderHoodDto>();
        //            var doc = XDocument.Parse(xmlResponse);

        //            foreach (var order in doc.Descendants("order"))
        //            {
        //                var o = new OrderHoodDto
        //                {
        //                    OrderId = order.Element("orderId")?.Value,
        //                    BuyerUsername = order.Element("buyerUsername")?.Value,
        //                    Status = order.Element("orderStatus")?.Value
        //                };

        //                foreach (var item in order.Descendants("item"))
        //                {
        //                    o.Items.Add(new OrderItemHoodDto
        //                    {
        //                        Title = item.Element("title")?.Value,
        //                        Quantity = int.TryParse(item.Element("quantity")?.Value, out var qty) ? qty : 0,
        //                        Price = decimal.TryParse(item.Element("price")?.Value, out var pr) ? pr : 0
        //                    });
        //                }

        //                orders.Add(o);
        //            }

        //            return orders;
        //        }

        // ✅ CATEGORIES
        //        public async Task<List<CategoryHoodDto>> GetCategoriesAsync()
        //        {
        //            string requestXml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
        //<hood>
        //  <api user=""{_username}"" password=""{_password}"">
        //    <function>categoryList</function>
        //  </api>
        //</hood>";

        //            var xmlResponse = await SendXmlRequestAsync(requestXml);
        //            var categories = new List<CategoryHoodDto>();
        //            var doc = XDocument.Parse(xmlResponse);

        //            foreach (var cat in doc.Descendants("category"))
        //            {
        //                categories.Add(new CategoryHoodDto
        //                {
        //                    Id = cat.Element("categoryId")?.Value,
        //                    Name = cat.Element("name")?.Value
        //                });
        //            }

        //            return categories;
        //        }

        // ✅ CUSTOMERS (via orders)
        //public async Task<List<string>> GetCustomersAsync()
        //{
        //    var orders = await GetOrdersAsync(DateTime.UtcNow.AddMonths(-3), DateTime.UtcNow);
        //    return orders.Select(o => o.BuyerUsername).Distinct().ToList();
        //}

        // ✅ SUPPLIER (you)
        public Task<string> GetSuppliersAsync()
        {
            return Task.FromResult(_username);
        }
    }


}
