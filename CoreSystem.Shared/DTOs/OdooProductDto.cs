using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs
{
    public class OdooProductDto
    {
        public int ProductId { get; set; }  // Product ID from Odoo
        public string Sku { get; set; }     // SKU of the product
        public List<OdooVariantDto> Variants { get; set; }  // List of variants for the product

        public OdooProductDto()
        {
            Variants = new List<OdooVariantDto>();
        }
    }

    public class OdooVariantDto
    {
        public int VariantId { get; set; }   // Variant ID from Odoo
        public string Sku { get; set; }      // SKU of the variant
        public string VariantName { get; set; } // Optional: Name or description of the variant
    }

    public class OdooStockDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public int LocationId { get; set; }
    }

}
