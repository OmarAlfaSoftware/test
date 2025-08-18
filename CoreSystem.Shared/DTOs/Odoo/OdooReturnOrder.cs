using System.Collections.Generic;


    public class OdooReturnOrder
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string State { get; set; } = "draft";
        public string? Origin { get; set; }
        public string? ReturnReason { get; set; }
        public string? Notes { get; set; }
        public string CreateDate { get; set; } = string.Empty;
        public string? DateDone { get; set; }
        public int PartnerId { get; set; }
        public string? PartnerName { get; set; }
        public string? AmazonOrderId { get; set; }
        public string? AmazonReturnId { get; set; }
        public List<OdooReturnOrderLine> ReturnLines { get; set; } = new();
        public string? CarrierName { get; set; }
        public string? TrackingNumber { get; set; }
    }

    public class OdooReturnOrderLine
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSku { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal QuantityDelivered { get; set; }
        public string? ReturnReason { get; set; }
        public string? Condition { get; set; }
        public string? Notes { get; set; }
        public string? AmazonOrderItemId { get; set; }
    }

