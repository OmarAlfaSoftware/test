using System.Collections.Generic;
using System.Text.Json.Serialization;


public class OdooOrder
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int PartnerId { get; set; }
    public string DateOrder { get; set; } = string.Empty;
    public string ValidityDate { get; set; } = string.Empty;
    public int PricelistId { get; set; } = 1; // Default pricelist
    public int PaymentTermId { get; set; } = 1; // Default payment term
    public int TeamId { get; set; } = 1; // Default sales team
    public int CompanyId { get; set; } = 1; // Default company
    public string State { get; set; } = "sale"; // Default state
    public string ClientOrderRef { get; set; } = string.Empty; // Amazon Order ID
    public string? AmazonOrderId { get; set; }
    public List<OdooOrderLine> OrderLine { get; set; } = new();
    public string Note { get; set; } = string.Empty;
    public decimal AmountUntaxed { get; set; }
    public decimal AmountTax { get; set; }
    public decimal AmountTotal { get; set; }
    public OdooPartner? PartnerInvoiceId { get; set; }
    public OdooPartner? PartnerShippingId { get; set; }
    public string Origin { get; set; } = "Amazon";
}

public class OdooOrderLine
{
    public int? Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal ProductUomQty { get; set; }
    public decimal PriceUnit { get; set; }
    public decimal PriceSubtotal { get; set; }
    public decimal PriceTotal { get; set; }
    public decimal PriceTax { get; set; }
    public int OrderId { get; set; }
    public int Sequence { get; set; }
    public string ProductUom { get; set; } = "1"; // Default UoM
    public string AmazonOrderItemId { get; set; } = string.Empty;
    public List<int> TaxIds { get; set; } = new();
}

public class OdooPartner
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Street2 { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int? StateId { get; set; }
    public string Zip { get; set; } = string.Empty;
    public int? CountryId { get; set; }
    public bool IsCompany { get; set; } = false;
    public int? ParentId { get; set; }
    public string Type { get; set; }
    public int CustomerRank { get; set; }// Default customer rank
    public int SupplierRank { get; set; }  
}
