using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.enums
{
    public enum OdooOrderStatus
    {
         sale = 1 ,
        cancel = 2,
        invoiced = 3,
        draft = 4
    }

    public enum ShipmentStatus
    {
        Draft = 1,     
        Waiting = 2,    
        Assigned = 3,   
        Done = 4,       
        Canceled = 5    
    }

    public enum InvoiceStatus
    {
        Draft,      // 'draft' in Odoo: The invoice is in draft stage.
        Open,       // 'open' in Odoo: The invoice is open and awaiting payment.
        Paid,       // 'paid' in Odoo: The invoice has been paid.
        Canceled,   // 'cancel' in Odoo: The invoice is canceled.
        Posted,     // 'posted' in Odoo: The invoice is validated and posted to the accounting system.
        Unposted    // 'unposted' in Odoo: The invoice is created but not yet posted.
    }


}
