using System.Text.Json.Serialization;

namespace CoreSystem.Shared.Config
{
    /// <summary>
    /// Base configuration class for marketplace integrations.
    /// </summary>
    public abstract class MarketplaceConfig
    {
        /// <summary>
        /// Gets or sets a unique identifier for this configuration.
        /// </summary>
        public string AccountId { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// Gets or sets a friendly display name for this marketplace account configuration.
        /// </summary>
        public string AccountName { get; set; } = "New Marketplace Account";

        /// <summary>
        /// Gets or sets the marketplace application Client ID.
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets the marketplace application Client Secret.
        /// </summary>
        public string ClientSecret { get; set; }

        /// <summary>
        /// Gets or sets the OAuth2 refresh token for authentication.
        /// </summary>
        public string RefreshToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this account is active.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the sync interval in minutes.
        /// </summary>
        public int SyncIntervalMinutes { get; set; } = 60;

        /// <summary>
        /// Gets or sets the price markup percentage for marketplace listings.
        /// </summary>
        public int PriceMarkupPercent { get; set; } = 10;

        /// <summary>
        /// Gets or sets the minimum stock threshold. Items below this will not be listed.
        /// </summary>
        public int? MinStock { get; set; }

        /// <summary>
        /// Gets or sets the maximum stock threshold. Listed quantity will be capped at this value.
        /// </summary>
        public int? MaxStock { get; set; }

        /// <summary>
        /// Gets or sets the redirect URI for OAuth2 authentication.
        /// </summary>
        public string RedirectUri { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to use the sandbox/test environment.
        /// </summary>
        public bool UseSandbox { get; set; } = false;

        /// <summary>
        /// Gets or sets the date and time when the configuration was last modified.
        /// </summary>
        public DateTime LastModified { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the date and time when the tokens were last refreshed.
        /// </summary>
        [JsonIgnore]
        public DateTime? LastTokenRefresh { get; set; }

        /// <summary>
        /// Gets a value indicating whether the configuration is complete and valid.
        /// </summary>
        [JsonIgnore]
        public bool IsValid =>
            !string.IsNullOrEmpty(ClientId) &&
            !string.IsNullOrEmpty(ClientSecret) &&
            !string.IsNullOrEmpty(RefreshToken);

        /// <summary>
        /// Gets the marketplace type for this configuration.
        /// </summary>
        public abstract MarketplaceType MarketplaceType { get; }

        /// <summary>
        /// Creates a clone of the current configuration.
        /// </summary>
        public abstract MarketplaceConfig Clone();
    }

    /// <summary>
    /// Enum representing the supported marketplace types.
    /// </summary>
    public enum MarketplaceType
    {
        Ebay,
        Otto,
        Kaufland,
        TecDoc,
        Amazon
    }
}