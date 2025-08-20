using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.MarketplacesDtos
{
    public class MMCustomerDTO
    {
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string VatNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Street { get; set; }
        public string Street2 { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string CurrencyName { get; set; }
        public string CompanyType { get; set; } // person/company
        public string Language { get; set; }
        public string Website { get; set; }
        public DateTime? CreatedOn { get; set; }
    }



    public class MMOrderDTO
    {
        public string OrderNumber { get; set; }
        public int OrderStatus { get; set; }
        public string OrderStatusName => Enum.IsDefined(typeof(OrderStatus), OrderStatus)
        ? ((OrderStatus)OrderStatus).ToString()
        : "Unknown";
        public int kMarketplaceAccountId { get; set; }
        public string CustomerHint { get; set; }

        public string InternalHint { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime ShippingTime { get; set; }
        public MMCustomerDTO Customer { get; set; } // Add the full customer data here
        public MPCustomerAddressDto? Address { get; set; }
        public List<MPOrderPositionDTO> Positions { get; set; } = new();
        public int? kMarketplaceId { get; set; } // Nullable to allow for cases where this might not be set
        public string? EDIOrdersMessage { get; set; }

        public List<InvoiceDTO> Invoices { get; set; } = new();
        public List<ShipmentDTO> Shipments { get; set; } = new();


    }




    public class InvoiceDTO
    {
        public string InvoiceNumber { get; set; }          // invoice name
        public DateTime InvoiceDate { get; set; }          // invoice_date
        public decimal TotalAmount { get; set; }           // amount_total
        public string Status { get; set; }                 // state
        public string Currency { get; set; }               // currency_id[1]
    }

    public class ShipmentDTO
    {
        public string ShipmentNumber { get; set; }         // picking name
        public DateTime ScheduledDate { get; set; }        // scheduled_date
        public string Status { get; set; }                 // state
        public string CarrierName { get; set; }            // carrier_id[1]
        public string TrackingReference { get; set; }      // carrier_tracking_ref
    }



}
