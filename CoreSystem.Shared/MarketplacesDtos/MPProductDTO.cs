
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.MarketplacesDtos;

public class MPProductDTO
{
    public int Id { get; set; } = 0;
    public string Sku { get; set; }
    public string Name { get; set; }
    public double NetPrice { get; set; } = 0;
    public bool Enabled { get; set; } = false;
    public bool StockEnabled { get; set; } = false;
    public double PackedWeight { get; set; } = 0;
    public double Length { get; set; } = 0;
    public double Width { get; set; } = 0;
    public double Weight { get; set; } = 0;
    public int HandlingTime { get; set; } = 0;
    public string GTIN { get; set; } = string.Empty;
    public string MPN { get; set; } = string.Empty;
    public string ASIN { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string UPC { get; set; } = string.Empty;
    public string OriginCountry { get; set; } = string.Empty;
    public string TaricCode { get; set; } = string.Empty;
    public int kMarketplaceId { get; set; }
    public int kMarketplaceAccountId { get; set; }
    public string ShortDescription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;






    public MPSupplierDTO? MPSupplierDTO { get; set; }
    public MPManufacturerDto? MPManufacturerDto { get; set; }
    public MPConditionDto MPConditionDto { get; set; }
    public MPSalesChannelProductMappingDto? MPSalesChannelProductMappingDto { get; set; }
    public MPCategoryDto Category { get; set; }
    public MPResponsiblePersonGPSRDto? ResponsiblePersonGPSR { get; set; }
    public MPVatTypeDto? MPVatTypeDto { get; set; }
    public List<MPVariantDto> Variants { get; set; } = [];


}


