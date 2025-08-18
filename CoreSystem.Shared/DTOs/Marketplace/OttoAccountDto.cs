using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs.Marketplace
{
    public class OttoAccountDto
    {
        public int Id { get; set; }
        public string ClientId { get; set; }
        public string AccountName { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? TokenExpiry { get; set; }
        public string ClientEmail { get; set; }
        public string ClientSecret { get; set; }
        public DateTime? LastSyncProducts { get; set; }
        public DateTime LastSyncOrders { get; set; }
        public DateTime? LastSyncShipments { get; set; }
    }
}
