using CoreSystem.BL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Interfaces
{
    public interface IOdooService
    {
        Task<List<OdooProduct>> GetProductsToSync(DateTime? lastSyncTime = null, CancellationToken cancellationToken = default);
        Task<List<OdooCustomer>> GetCustomersToSync(DateTime? lastSyncTime = null, CancellationToken cancellationToken = default);
        Task<OdooOrder> CreateOrderAsync(OdooOrder order, CancellationToken cancellationToken = default);
        Task<OdooOrder> UpdateOrderStatusAsync(string amazonOrderId, string status, CancellationToken cancellationToken = default);
        Task<OdooPartner?> FindOrCreatePartnerAsync(OdooPartner partner, CancellationToken cancellationToken = default);
        Task<OdooProduct?> FindProductBySkuAsync(string sku, CancellationToken cancellationToken = default);

        // Additional methods for return order synchronization
        Task<OdooSearchResult<T>> SearchReadAsync<T>(
            string model,
            List<object[]>? domain = null,
            List<string>? fields = null,
            int limit = 100,
            int offset = 0,
            string? order = null,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateRecordAsync(
            string model,
            int[]? ids,
            Dictionary<string, object> values,
            CancellationToken cancellationToken = default);

        Task<OdooProduct> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);
    }
}
