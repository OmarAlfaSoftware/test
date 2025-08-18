using CoreSystem.Shared.Config;

namespace CoreSystem.Shared.Config
{
    /// <summary>
    /// Configuration class for Otto integration.
    /// </summary>
    public class OttoConfig : MarketplaceConfig
    {
        /// <summary>
        /// Gets or sets the default carrier for shipping.
        /// </summary>
        public string DefaultCarrier { get; set; } = "DHL";

        /// <summary>
        /// Gets or sets the default category ID for products.
        /// </summary>
        public string DefaultCategoryId { get; set; }

        /// <summary>
        /// Gets or sets the delivery time in days to display on listings.
        /// </summary>
        public int DeliveryTimeDays { get; set; } = 3;

        /// <summary>
        /// Gets the marketplace type for this configuration.
        /// </summary>
        public override MarketplaceType MarketplaceType => MarketplaceType.Otto;

        /// <summary>
        /// Creates a clone of the current configuration.
        /// </summary>
        public override MarketplaceConfig Clone()
        {
            return new OttoConfig
            {
                AccountId = this.AccountId,
                AccountName = this.AccountName,
                ClientId = this.ClientId,
                ClientSecret = this.ClientSecret,
                RefreshToken = this.RefreshToken,
                IsActive = this.IsActive,
                SyncIntervalMinutes = this.SyncIntervalMinutes,
                PriceMarkupPercent = this.PriceMarkupPercent,
                DefaultCarrier = this.DefaultCarrier,
                DefaultCategoryId = this.DefaultCategoryId,
                DeliveryTimeDays = this.DeliveryTimeDays,
                MinStock = this.MinStock,
                MaxStock = this.MaxStock,
                RedirectUri = this.RedirectUri,
                UseSandbox = this.UseSandbox,
                LastModified = this.LastModified,
                LastTokenRefresh = this.LastTokenRefresh
            };
        }
    }
}