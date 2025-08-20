using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.DTOs
{
    public class InvoiceFileDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public string PdfBase64 { get; set; }
        public int OdooInvoiceId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public int OrderId { get; set; }
    }
}
