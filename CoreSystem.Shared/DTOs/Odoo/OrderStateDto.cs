using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs.Odoo
{
    public class OrderStateDto
    {
        public string OrderNumber { get; set; }
        public string State { get; set; }
    }


    // Odoo Order Data object (customizable based on your needs)
    public class OdooOrderData
    {
        public int OdooId { get; set; }
        public string OrderName { get; set; }  // The order's name (e.g., order number)
        public string OrderStatus { get; set; }  // The order's status (e.g., 'draft', 'sale', 'done')
        public bool InvoiceCreated { get; set; }  // Whether an invoice has been created for the order
        public string CustomerName { get; set; }  // The customer's name
        public List<OdooInvoiceData> Invoices { get; set; }  // List of invoices associated with the order
    }

    // Odoo Invoice Data object (customizable based on your needs)
    public class OdooInvoiceData
    {
        public int InvoiceId { get; set; }
        public string InvoiceStatus { get; set; }  // The invoice's status (e.g., 'draft', 'posted', etc.)
        public decimal AmountTotal { get; set; }  // The total amount of the invoice
        public DateTime InvoiceDate { get; set; }  // The invoice creation date
    }

    public class OrderInvoiceDto
    {
        public string OrderNumber { get; set; }
        public string OrderStatus { get; set; }
        public int InvoiceCount { get; set; }
        public List<InvoiceDto> Invoices { get; set; }

        public OrderInvoiceDto(string orderNumber, string orderStatus, int invoiceCount)
        {
            OrderNumber = orderNumber;
            OrderStatus = orderStatus;
            InvoiceCount = invoiceCount;
            Invoices = new List<InvoiceDto>();
        }
    }

    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceStatus { get; set; }
        public string InvoiceNumber { get; set; }  // Added InvoiceNumber property
        public decimal AmountTotal { get; set; }
        public DateTime InvoiceDate { get; set; }

        public InvoiceDto(int invoiceId, string invoiceStatus, string invoiceNumber, decimal amountTotal, DateTime invoiceDate)
        {
            InvoiceId = invoiceId;
            InvoiceStatus = invoiceStatus;
            InvoiceNumber = invoiceNumber;  // Assign to the new property
            AmountTotal = amountTotal;
            InvoiceDate = invoiceDate;
        }
    }


}
