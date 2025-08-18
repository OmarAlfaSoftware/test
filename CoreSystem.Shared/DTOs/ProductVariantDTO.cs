using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs
{
    internal class ProductVariantDTO
    {

            public string Name { get; set; }

            public int Id { get; set; }

            public string SKU { get; set; }

            public string Barcode { get; set; }

            public decimal Price { get; set; }

            public int Quantity { get; set; }

            public string Image { get; set; }

            public int? Product_Id { get; set; }

            public int? OdooId { get; set; }

            public double? Weight { get; set; }

            public double? Width { get; set; }

            public double? Length { get; set; }

            public double? PackedWeight { get; set; }

            public double? PackedLength { get; set; }

            public double? PackedWidth { get; set; }

            public List<OrderPositionDTO> OrderPositions { get; set; } = new();

            public List<ProductStockDTO> ProductStocks { get; set; } = new ();

            public List<AttributeItem> Variant_Attributes { get; set; } = new ();
        }
    
}
