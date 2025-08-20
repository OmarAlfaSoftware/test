using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoreSystem.Shared.Config
{
    /// <summary>
    /// Manages marketplace configuration persistence and loading.
    /// </summary>
    public class MarketplaceConfigManager
    {
        private readonly string _configFilePath;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

        private List<MarketplaceConfig> _cachedConfigs;

        /// <summary>
        /// Event raised when configurations change.
        /// </summary>
        public event EventHandler ConfigurationsChanged;

        /// <summary>
        /// Initializes a new instance of the MarketplaceConfigManager class.
        /// </summary>
        /// <param name="configFilePath">Path to the configuration file.</param>
        public MarketplaceConfigManager(string configFilePath = null)
        {
            // Default to application folder if not specified
            _configFilePath = configFilePath ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MarketplaceIntegration",
                "marketplace_configs.json");

            // Ensure directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(_configFilePath));

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // Add the converter
            _jsonOptions.Converters.Add(new MarketplaceConfigConverter());
        }

        /// <summary>
        /// Gets all marketplace configurations.
        /// </summary>
        /// <returns>List of marketplace configurations.</returns>
        public List<MarketplaceConfig> GetAllConfigurations()
        {
            _lock.EnterReadLock();
            try
            {
                if (_cachedConfigs == null)
                {
                    LoadConfigurations();
                }

                // Return a copy to prevent direct modification
                return _cachedConfigs.Select(c => c.Clone()).ToList();
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        /// <summary>
        /// Gets all eBay configurations.
        /// </summary>
        /// <returns>List of eBay configurations.</returns>
        public List<EbayConfig> GetAllEbayConfigurations()
        {
            return GetAllConfigurations()
                .Where(c => c is EbayConfig)
                .Cast<EbayConfig>()
                .ToList();
        }

        /// <summary>
        /// Gets all Otto configurations.
        /// </summary>
        /// <returns>List of Otto configurations.</returns>
        public List<OttoConfig> GetAllOttoConfigurations()
        {
            return GetAllConfigurations()
                .Where(c => c is OttoConfig)
                .Cast<OttoConfig>()
                .ToList();
        }

        /// <summary>
        /// Gets a marketplace configuration by ID.
        /// </summary>
        /// <param name="accountId">The account ID to look for.</param>
        /// <returns>The marketplace configuration or null if not found.</returns>
        public MarketplaceConfig GetConfiguration(string accountId)
        {
            _lock.EnterReadLock();
            try
            {
                if (_cachedConfigs == null)
                {
                    LoadConfigurations();
                }

                var config = _cachedConfigs.FirstOrDefault(c => c.AccountId == accountId);
                return config?.Clone();
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        /// <summary>
        /// Gets an eBay configuration by ID.
        /// </summary>
        /// <param name="accountId">The account ID to look for.</param>
        /// <returns>The eBay configuration or null if not found.</returns>
        public EbayConfig GetEbayConfiguration(string accountId)
        {
            var config = GetConfiguration(accountId);
            return config as EbayConfig;
        }

        /// <summary>
        /// Gets an Otto configuration by ID.
        /// </summary>
        /// <param name="accountId">The account ID to look for.</param>
        /// <returns>The Otto configuration or null if not found.</returns>
        public OttoConfig GetOttoConfiguration(string accountId)
        {
            var config = GetConfiguration(accountId);
            return config as OttoConfig;
        }

        /// <summary>
        /// Saves or updates a marketplace configuration.
        /// </summary>
        /// <param name="config">The configuration to save.</param>
        public void SaveConfiguration(MarketplaceConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            // Make a copy of the config before acquiring the lock
            var configCopy = config.Clone();

            _lock.EnterWriteLock();
            try
            {
                // Load configurations if needed, while holding the write lock
                if (_cachedConfigs == null)
                {
                    LoadConfigurations();
                }

                // Update or add
                configCopy.LastModified = DateTime.UtcNow;
                int index = _cachedConfigs.FindIndex(c => c.AccountId == configCopy.AccountId);
                if (index >= 0)
                {
                    _cachedConfigs[index] = configCopy;
                }
                else
                {
                    _cachedConfigs.Add(configCopy);
                }

                // Save to file
                SaveConfigurations();
            }
            finally
            {
                _lock.ExitWriteLock();
            }

            // Notify listeners outside the lock to prevent potential deadlocks
            ConfigurationsChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Deletes a marketplace configuration.
        /// </summary>
        /// <param name="accountId">The ID of the configuration to delete.</param>
        /// <returns>True if deleted, false if not found.</returns>
        public bool DeleteConfiguration(string accountId)
        {
            MarketplaceConfig config = null;

            // First, find the config with a read lock
            _lock.EnterReadLock();
            try
            {
                if (_cachedConfigs == null)
                {
                    LoadConfigurations();
                }

                int index = _cachedConfigs.FindIndex(c => c.AccountId == accountId);
                if (index < 0)
                {
                    return false;
                }

                // Store for later use
                config = _cachedConfigs[index];
            }
            finally
            {
                _lock.ExitReadLock();
            }

            // Now use a write lock to save the updated list
            _lock.EnterWriteLock();
            try
            {
                // Reload configurations to ensure we're working with the latest data
                LoadConfigurations();

                // Remove the config
                int index = _cachedConfigs.FindIndex(c => c.AccountId == accountId);
                if (index < 0)
                {
                    return false;
                }

                _cachedConfigs.RemoveAt(index);

                // Save to file
                SaveConfigurations();
            }
            finally
            {
                _lock.ExitWriteLock();
            }

            // Notify listeners outside the lock
            ConfigurationsChanged?.Invoke(this, EventArgs.Empty);
            return true;
        }

        /// <summary>
        /// Updates the refresh token for a configuration.
        /// </summary>
        /// <param name="accountId">The account ID.</param>
        /// <param name="refreshToken">The new refresh token.</param>
        /// <returns>True if updated, false if not found.</returns>
        public bool UpdateRefreshToken(string accountId, string refreshToken)
        {
            // Create a local variable to hold configuration
            MarketplaceConfig config = null;

            // First try to find the configuration with a read lock
            _lock.EnterReadLock();
            try
            {
                if (_cachedConfigs == null)
                {
                    // We need to release the read lock before acquiring write lock
                    _lock.ExitReadLock();
                    _lock.EnterWriteLock();
                    try
                    {
                        if (_cachedConfigs == null)
                        {
                            LoadConfigurations();
                        }
                        config = _cachedConfigs.FirstOrDefault(c => c.AccountId == accountId);
                    }
                    finally
                    {
                        _lock.ExitWriteLock();
                    }
                    return UpdateRefreshTokenImpl(config, refreshToken);
                }

                config = _cachedConfigs.FirstOrDefault(c => c.AccountId == accountId);
            }
            finally
            {
                if (_lock.IsReadLockHeld)
                {
                    _lock.ExitReadLock();
                }
            }

            return UpdateRefreshTokenImpl(config, refreshToken);
        }

        // Helper method to update the refresh token
        private bool UpdateRefreshTokenImpl(MarketplaceConfig config, string refreshToken)
        {
            if (config == null)
            {
                return false;
            }

            // Clone the config to avoid modifying the cached one directly
            var updatedConfig = config.Clone();
            updatedConfig.RefreshToken = refreshToken;
            updatedConfig.LastTokenRefresh = DateTime.UtcNow;
            updatedConfig.LastModified = DateTime.UtcNow;

            // Save the updated config
            SaveConfiguration(updatedConfig);
            return true;
        }

        /// <summary>
        /// Loads configurations from the file.
        /// </summary>
        private void LoadConfigurations()
        {
            if (!File.Exists(_configFilePath))
            {
                _cachedConfigs = new List<MarketplaceConfig>();
                return;
            }

            try
            {
                string json = File.ReadAllText(_configFilePath);
                var configs = JsonSerializer.Deserialize<List<MarketplaceConfig>>(json, _jsonOptions);
                _cachedConfigs = configs ?? new List<MarketplaceConfig>();
            }
            catch
            {
                // If there's an error loading, start with an empty list
                _cachedConfigs = new List<MarketplaceConfig>();
            }
        }

        /// <summary>
        /// Saves configurations to the file.
        /// </summary>
        private void SaveConfigurations()
        {
            try
            {
                string json = JsonSerializer.Serialize(_cachedConfigs, _jsonOptions);
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                // In a real implementation, log this error
                Console.WriteLine($"Error saving configurations: {ex.Message}");
                throw;
            }
        }
    }

    /// <summary>
    /// JSON converter for MarketplaceConfig to handle polymorphic serialization/deserialization.
    /// </summary>
    public class MarketplaceConfigConverter : JsonConverter<MarketplaceConfig>
    {
        public override MarketplaceConfig Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Create a new options instance without this converter to avoid infinite recursion
            var newOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = options.PropertyNamingPolicy,
                WriteIndented = options.WriteIndented,
                DefaultIgnoreCondition = options.DefaultIgnoreCondition,
                PropertyNameCaseInsensitive = options.PropertyNameCaseInsensitive
            };

            // We need to manually copy over any other converters except this one
            foreach (var converter in options.Converters)
            {
                if (!(converter is MarketplaceConfigConverter))
                {
                    newOptions.Converters.Add(converter);
                }
            }

            // Read the JSON document into a JsonDocument
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            // Determine the type from the marketplaceType property
            if (!root.TryGetProperty("marketplaceType", out var typeProperty))
            {
                throw new JsonException("Unable to determine marketplace type from JSON.");
            }

            var typeEnum = (MarketplaceType)typeProperty.GetInt32();
            string json = root.GetRawText();
            return typeEnum switch
            {
                MarketplaceType.Ebay => JsonSerializer.Deserialize<EbayConfig>(json, newOptions),
                MarketplaceType.Otto => JsonSerializer.Deserialize<OttoConfig>(json, newOptions),
                _ => throw new JsonException($"Unknown marketplace type: {typeEnum}")
            };

        }

        public override void Write(Utf8JsonWriter writer, MarketplaceConfig value, JsonSerializerOptions options)
        {
            // Create a new options instance without this converter to avoid infinite recursion
            var newOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = options.PropertyNamingPolicy,
                WriteIndented = options.WriteIndented,
                DefaultIgnoreCondition = options.DefaultIgnoreCondition,
                PropertyNameCaseInsensitive = options.PropertyNameCaseInsensitive
            };

            // We need to manually copy over any other converters except this one
            foreach (var converter in options.Converters)
            {
                if (!(converter is MarketplaceConfigConverter))
                {
                    newOptions.Converters.Add(converter);
                }
            }

            // Serialize the specific type
            JsonSerializer.Serialize(writer, value, value.GetType(), newOptions);
        }
    }
}