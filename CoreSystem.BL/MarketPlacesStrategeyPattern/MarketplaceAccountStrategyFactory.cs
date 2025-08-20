using CoreSystem.BL.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.MarketPlacesStrategeyPattern
{
    public class MarketplaceAccountStrategyFactory : IMarketplaceAccountStrategyFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public MarketplaceAccountStrategyFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IMarketPlaceTypeStrategy? GetStrategy(string marketplaceName)
        {
            return marketplaceName.ToLower() switch
            {
                "shopify" => _serviceProvider.GetService<ShopifyAccountStrategy>(),
                "kaufland" => _serviceProvider.GetService<KauflandAccountStrategy>(),
                "odoo" => _serviceProvider.GetService<OdooAccountStrategy>(),
                "otto" => _serviceProvider.GetService<OttoAccountStrategy>(),
                _ => null
            };
        }

    }
}
