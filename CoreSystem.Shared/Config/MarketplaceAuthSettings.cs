using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.Config
{
    public static class MarketplaceAuthSettings
    {
        public static class Ebay
        {
            public const string ClientId = "TecseeGm-TestOdoo-PRD-6261c5cd3-9a040cc5";
            public const string ClientSecret = "PRD-261c5cd30999-44ad-4af2-8cc0-cd92";
            public const string RedirectUri = "Tecsee_GmbH-TecseeGm-TestOd-hpzzoq";
            public const string Scope =
                "https://api.ebay.com/oauth/api_scope " +
                "https://api.ebay.com/oauth/api_scope/sell.inventory " +
                "https://api.ebay.com/oauth/api_scope/sell.fulfillment";
        }

        public static class Otto
        {
            public const string ClientId = "473243df-5244-4442-beee-a5ea707776c7";
            public const string ClientSecret = "e99f3ffc-49c6-4f86-86d7-d97fb653967d";
            public const string RedirectUri = "https://oauth.pstmn.io/v1/callback";
        }

        public static class Amazon
        {
            public const string ClientId = "AMAZON_CLIENT_ID";
            public const string ClientSecret = "AMAZON_CLIENT_SECRET";
            public const string RedirectUri = "https://your-backend-url.com/amazon/oauth/callback";
        }

        public static class Kaufland
        {
            public const string ClientId = "35e941f933074ddd36e24cbeedbee1a1";
            public const string ClientSecret = "82ba3f813139d6e9e708415716fc52cb2a214b811519963827feb6985103f2a5";
        }

        public static class TecDoc
        {
            public const string ClientId = "TECDOC_CLIENT_ID";
            public const string ClientSecret = "TECDOC_CLIENT_SECRET";
            public const string RedirectUri = "https://your-backend-url.com/tecdoc/oauth/callback";
        }
        public static class Shopify
        {
            public const string StoreName = "dev-tecsee.myshopify.com";
            public const string ApiToken = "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";
        }
    }
}

