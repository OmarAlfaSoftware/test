using CoreSystem.Shared.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.DAL.Context.Models
{
    public partial class tOrder
    {
        [NotMapped]
        public OrderStatus OrderStatusEnum => (OrderStatus)iOrderStatus;
    }
}
