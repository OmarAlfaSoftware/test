using CoreSystem.Shared.Infrastructure.ValidationAttributes;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CoreSystem.Shared.HttpModels.Request
{
    public class CreateOttoProductRequest
    {
        [JsonPropertyName("productVariations")]
        public List<CreateOttoProductVariation> ProductVariations { get; set; } = new();
    }

    public class CreateOttoProductVariation
    {
        [JsonPropertyName("sku")]
        [StringLength(50, ErrorMessage = "SKU must be 50 characters long.")]
        public string Sku { get; set; }

        [JsonPropertyName("ean")]
        [NotStartWith2(ErrorMessage = "EAN must not start with 2.")]
        [StringLength(50, ErrorMessage = "EAN must be 50 characters long.")]
        public string? Ean { get; set; }

        [JsonPropertyName("productReference")]
        [StringLength(50, ErrorMessage = "productReference must be 50 characters long.")]
        public string? ProductReference { get; set; }

        [JsonPropertyName("productDescription")]
        public CreateProductDescription ProductDescription { get; set; }

        [JsonPropertyName("pricing")]
        public CreatePricing Pricing { get; set; }

        [JsonPropertyName("mediaAssets")]
        public List<CreateMediaAsset>? MediaAssets { get; set; }

        [JsonPropertyName("compliance")]
        public CreateCompliance? Compliance { get; set; }

        [JsonPropertyName("logistics")]
        public CreateLogistics? Logistics { get; set; }

        [JsonPropertyName("pzn")]
        public string? Pzn { get; set; }

        [JsonPropertyName("mpn")]
        public string? Mpn { get; set; }

        [JsonPropertyName("releaseDate")]
        public DateTime? ReleaseDate { get; set; }

        [JsonPropertyName("order")]
        public CreateOrder? Order { get; set; }
    }

    public class CreateProductDescription
    {
        [JsonPropertyName("brandId")]
        public string BrandId { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("productLine")]
        public string? ProductLine { get; set; }

        [JsonPropertyName("productionDate")]
        public DateTime? ProductionDate { get; set; }

        [JsonPropertyName("multiPack")]
        public bool? MultiPack { get; set; }

        [JsonPropertyName("bundle")]
        public bool? Bundle { get; set; }

        [JsonPropertyName("fscCertified")]
        public bool? FscCertified { get; set; }

        [JsonPropertyName("disposal")]
        public bool? Disposal { get; set; }

        [JsonPropertyName("productUrl")]
        public string? ProductUrl { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("bulletPoints")]
        public List<string>? BulletPoints { get; set; }

        [JsonPropertyName("attributes")]
        public List<CreateProductAttribute>? Attributes { get; set; }
    }

    public class CreateProductAttribute
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("values")]
        public List<string> Values { get; set; }

        [JsonPropertyName("additional")]
        public bool? Additional { get; set; }
    }

    public class CreatePricing
    {
        [JsonPropertyName("standardPrice")]
        public CreatePriceAmount StandardPrice { get; set; }

        [JsonPropertyName("vat")]
        public string Vat { get; set; }

        [JsonPropertyName("msrp")]
        public CreatePriceAmount? Msrp { get; set; }

        [JsonPropertyName("sale")]
        public CreateSaleInfo? Sale { get; set; }

        [JsonPropertyName("normPriceInfo")]
        public CreateNormPriceInfo? NormPriceInfo { get; set; }
    }

    public class CreatePriceAmount
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "EUR";
    }

    public class CreateSaleInfo
    {
        [JsonPropertyName("salePrice")]
        public CreatePriceAmount SalePrice { get; set; }

        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public DateTime EndDate { get; set; }
    }

    public class CreateNormPriceInfo
    {
        [JsonPropertyName("normAmount")]
        public int NormAmount { get; set; }

        [JsonPropertyName("normUnit")]
        public string NormUnit { get; set; }

        [JsonPropertyName("salesAmount")]
        public int SalesAmount { get; set; }

        [JsonPropertyName("salesUnit")]
        public string SalesUnit { get; set; }
    }

    public class CreateMediaAsset
    {
        [JsonPropertyName("location")]
        public string Location { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }
    }

    public class CreateCompliance
    {
        [JsonPropertyName("productSafety")]
        public CreateProductSafety? ProductSafety { get; set; }

        [JsonPropertyName("foodInformation")]
        public CreateFoodInformation? FoodInformation { get; set; }
    }

    public class CreateProductSafety
    {
        [JsonPropertyName("addresses")]
        public List<CreateComplianceAddress> Addresses { get; set; }
    }

    public class CreateFoodInformation
    {
        [JsonPropertyName("addresses")]
        public List<CreateComplianceAddress> Addresses { get; set; }
    }

    public class CreateComplianceAddress
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("roles")]
        public List<string> Roles { get; set; }

        [JsonPropertyName("regionCode")]
        public string RegionCode { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("phone")]
        public string? Phone { get; set; }

        [JsonPropertyName("components")]
        public List<string>? Components { get; set; }
    }

    public class CreateOrder
    {
        [JsonPropertyName("maxOrderQuantity")]
        public CreateMaxOrderQuantity? MaxOrderQuantity { get; set; }
    }

    public class CreateMaxOrderQuantity
    {
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("periodInDays")]
        public int PeriodInDays { get; set; }
    }

    public class CreateLogistics
    {
        [JsonPropertyName("packingUnitCount")]
        public int PackingUnitCount { get; set; }

        [JsonPropertyName("packingUnits")]
        public List<CreatePackingUnit> PackingUnits { get; set; }
    }

    public class CreatePackingUnit
    {
        [JsonPropertyName("weight")]
        public int Weight { get; set; }

        [JsonPropertyName("width")]
        public int Width { get; set; }

        [JsonPropertyName("height")]
        public int Height { get; set; }

        [JsonPropertyName("length")]
        public int Length { get; set; }
    }
}