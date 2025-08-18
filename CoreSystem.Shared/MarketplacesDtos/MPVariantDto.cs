using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.MarketplacesDtos
{
    public class MPVariantDto
    {
        public string Sku { get; set; } = null!;
        public string Barcode { get; set; } = null!;
        public decimal NetPrice { get; set; }
        public int Quantity { get; set; }
        public string Name { get; set; }
        public double? Weight { get; set; }

        public double? Width { get; set; }

        public double? Length { get; set; }

        public double? PackedWeight { get; set; }

        public double? PackedLength { get; set; }

        public double? PackedWidth { get; set; }
        public Dictionary<string, string> Attributes { get; set; } = new();
    }
}
