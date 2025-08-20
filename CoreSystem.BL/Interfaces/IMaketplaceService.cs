using CoreSystem.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Interfaces
{
    public interface IMaketplaceService
    {
        Task<Result<List<MPProductDTO>>> GetProductsWithVariants();
        Task<Result<List<MPOrderDTO>>> GetOrders();
        Task<Result<List<MPCustomerDTO>>> GetCustomers();
        Task<Result> CreateProduct(MPProductDTO product);
        Task<Result> UpdateProduct (MPProductDTO product);
        Task<Result> UpdateStock(List<MPProductStockDTO> productStock);

    }
}
