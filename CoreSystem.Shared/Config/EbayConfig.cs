
using CoreSystem.Shared.Config;

public class EbayConfig : MarketplaceConfig
{
    public int DeliveryTimeDays { get; set; } = 3;
    public string AccessToken { get; set; }
    public DateTime? TokenExpiry { get; set; }
    public int? DatabaseConfigId { get; set; }

    public int MarketplaceConfigurationId { get; set; }  

    public string ShippingProvider { get; set; } = "FEDEX";

    public override CoreSystem.Shared.Config.MarketplaceType MarketplaceType => CoreSystem.Shared.Config.MarketplaceType.Ebay;

    public override MarketplaceConfig Clone()
    {
        return new EbayConfig
        {
            AccountId = this.AccountId,
            AccountName = this.AccountName,
            ClientId = this.ClientId,
            ClientSecret = this.ClientSecret,
            RefreshToken = this.RefreshToken,
            AccessToken = this.AccessToken,                        // ✅ clone token
            TokenExpiry = this.TokenExpiry,                        // ✅ clone expiry
            DatabaseConfigId = this.DatabaseConfigId,              // ✅ clone DB id
            IsActive = this.IsActive,
            SyncIntervalMinutes = this.SyncIntervalMinutes,
            PriceMarkupPercent = this.PriceMarkupPercent,
            DeliveryTimeDays = this.DeliveryTimeDays,
            ShippingProvider = this.ShippingProvider,
            MinStock = this.MinStock,
            MaxStock = this.MaxStock,
            RedirectUri = this.RedirectUri,
            UseSandbox = this.UseSandbox,
            LastModified = this.LastModified,
            LastTokenRefresh = this.LastTokenRefresh,
            MarketplaceConfigurationId = this.MarketplaceConfigurationId
        };
    }

}
