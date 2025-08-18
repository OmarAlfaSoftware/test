using System;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;


    public class OdooProduct
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonPropertyName("default_code")]
        public string DefaultCode { get; set; } = string.Empty;
        
        [JsonPropertyName("barcode")]
        public string Barcode { get; set; } = string.Empty;
        
        [JsonPropertyName("list_price")]
        public decimal ListPrice { get; set; }
        
        [JsonPropertyName("standard_price")]
        public decimal StandardPrice { get; set; }
        
        [JsonPropertyName("categ_id")]
        public int? CategId { get; set; }
        
        public string CategName { get; set; } = string.Empty;
        
        [JsonPropertyName("uom_id")]
        public int? UomId { get; set; }
        
        public string UomName { get; set; } = string.Empty;
        
        [JsonPropertyName("active")]
        public bool Active { get; set; } = true;
        
        [JsonPropertyName("type")]
        public string Type { get; set; } = "product";
        
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        
        [JsonPropertyName("description_purchase")]
        public string DescriptionPurchase { get; set; } = string.Empty;
        
        [JsonPropertyName("description_sale")]
        public string DescriptionSale { get; set; } = string.Empty;
        
        [JsonPropertyName("weight")]
        public double? Weight { get; set; }
        
        [JsonPropertyName("volume")]
        public double? Volume { get; set; }
        
        [JsonPropertyName("tracking")]
        public string Tracking { get; set; } = "none";
        
        [JsonPropertyName("sale_ok")]
        public bool? SaleOk { get; set; } = true;
        
        [JsonPropertyName("purchase_ok")]
        public bool? PurchaseOk { get; set; } = true;
        
        [JsonPropertyName("pos_categ_id")]
        public int? PosCategId { get; set; }
        
        public string PosCategName { get; set; } = string.Empty;
        
        [JsonPropertyName("image_512")]
        public string ImageSmall { get; set; } = string.Empty;
        
        [JsonPropertyName("image_1024")]
        public string ImageMedium { get; set; } = string.Empty;
        
        [JsonPropertyName("image_1920")]
        public string ImageLarge { get; set; } = string.Empty;
        
        // Additional properties from the removed class
        [JsonPropertyName("qty_available")]
        public double QuantityAvailable { get; set; }
        
        [JsonPropertyName("brand_id")]
        public OdooBrand? Brand { get; set; }
        
        [JsonPropertyName("condition")]
        public string Condition { get; set; } = string.Empty;
        
        [JsonPropertyName("write_date")]
        public DateTime LastUpdated { get; set; }
    }

