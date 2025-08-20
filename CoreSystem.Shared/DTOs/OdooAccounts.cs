using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs
{
    public class OdooAccounts
    {
        public string URL { get; set; }

        public string DataBaseName { get; set; }

        public string UserName { get; set; }

        public string AccountName { get; set; }

        public string Password { get; set; }
        public int? marketplaceTypeId { get; set; }
        public string marketplaceTypeName { get; set; }

        public bool? SyncProducts { get; set; }

        public bool? SyncCustomers { get; set; }

        public bool? SyncSuppliers { get; set; }
        public bool? SyncOrders { get; set; }
        public int? Id { get; set; }
    }
}
