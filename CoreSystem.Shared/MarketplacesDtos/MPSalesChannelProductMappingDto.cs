using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs
{
    public class MPSalesChannelProductMappingDto
    {
        public bool Enabled { get; set; }
        public int SurchargeType { get; set; }
        public double SurchargeAmount { get; set; }
    }
}
