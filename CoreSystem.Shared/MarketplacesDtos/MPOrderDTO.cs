
using CoreSystem.Shared.enums;
using CoreSystem.Shared.MarketplacesDtos;

public class MPOrderDTO
{
    public string OrderNumber { get; set; }
    public int OrderStatus { get; set; }
    public OdooOrderStatus? OdooOrderStatus { get; set; } 
    public string OrderStatusName => Enum.IsDefined(typeof(OrderStatus), OrderStatus)
    ? ((OrderStatus)OrderStatus).ToString()
    : "Unknown";
    public int kMarketplaceAccountId { get; set; }
    public string CustomerHint { get; set; }

    public string InternalHint { get; set; }
    public DateTime CreationTime { get; set; }
    public DateTime ShippingTime { get; set; }
    public MPCustomerDTO Customer { get; set; } // Add the full customer data here
    public MPCustomerAddressDto? Address { get; set; }
    public List<MPOrderPositionDTO> Positions { get; set; } = new();
    public int? kMarketplaceId { get; set; } // Nullable to allow for cases where this might not be set
    public string? EDIOrdersMessage { get; set; }

    public List<InvoiceDTO> Invoices { get; set; } = new();
    public List<ShipmentDTO> Shipments { get; set; } = new();

    public bool IsInvoiced => Invoices.Any(i => i.Status == InvoiceStatus.Posted);
    public bool IsShipped => Shipments.Any(s => s.Status == ShipmentStatus.Done);
}
public class InvoiceDTO
{
    public string InvoiceNumber { get; set; }          // invoice name
    public DateTime InvoiceDate { get; set; }          // invoice_date
    public DateTime DueDate { get; set; }
    public decimal TotalAmountWithTax { get; set; }
    public decimal TotalAmountWithoutTax { get; set; }
    public decimal TaxAmount { get; set; }
    public InvoiceStatus Status { get; set; }                 // state
    public string Currency { get; set; }               // currency_id[1]

}

public class ShipmentDTO
{
    public string ShipmentNumber { get; set; }         // picking name
    public DateTime ScheduledDate { get; set; }        // scheduled_date
    public ShipmentStatus Status { get; set; }                 // state
    public CarrierDto Carrier { get; set; }            // carrier_id[1]
    public string TrackingReference { get; set; }      // carrier_tracking_ref
    public string DeliveryAddress { get; set; }
    public string NVE_SSCC { get; set; }
    public string ModeOfTransport { get; set; } = "30";
}


public class CarrierDto
{
    public string Name { get; set; }
    public string GLN { get; set; }
}