
using CoreSystem.Shared.MarketplacesDtos;

public class MPOrderPositionDTO
{
    public int PositionType { get; set; }
    public string Name { get; set; }
    public double UnitPrice { get; set; }
    public double PriceWithTax { get; set; }
    public double PriceWithoutTax { get; set; }
    public double TaxAmount { get; set; }
    public double Vat { get; set; }
    public int Quantity { get; set; }
    public int QuantityShipped { get; set; }
    public string PositionHint { get; set; }
    public string EdiItemSection { get; set; }
    public string LineItemNumber { get; set; }
    public int FulfillableQuantity { get; set; }
    public MPTaxDto MPTax { get; set; }
    public MPVariantDto MPVariantDto { get; set; }
}
public class MPTaxDto
{
    public string Name { get; set; } = string.Empty;
    public double Rate { get; set; }
    public int TaxType { get; set; } // 0 = VAT, 1 = Shipping, 2 = Payment
}