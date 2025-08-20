using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.enums
{
    public enum  MediaMarktOrderMessageStatus
    {
        OrderSavedFromSFTP = 1,
        SentToOdoo = 2,
        cancelled = 3,
        OrderResponseSent = 4,
        OrderInvoicSent = 5,
        OrderDesadvSent = 6,
    }

    public enum EDIMessage
    {
        ORDERS,
        ORDRSP,
        DESADV,
        INVOIC
    }
}
