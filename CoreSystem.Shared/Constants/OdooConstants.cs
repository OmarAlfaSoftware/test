
/// <summary>
/// Contains constants used throughout the Odoo integration.
/// </summary>
public static class OdooConstants
{
    #region Configuration Keys
    public class ConfigKeys
    {
        public string BaseUrl ;
        public string Database ;
        public string Username ;
        public string Password;
    }
    #endregion

    #region API Endpoints
    public static class Endpoints
    {
        public const string JsonRpc = "jsonrpc";
        public const string Authenticate = "/web/session/authenticate";
    }
    #endregion

    #region Model Names
    public static class Models
    {
        public const string Product = "product.product";
        public const string Partner = "res.partner";
        public const string SaleOrder = "sale.order";
    }
    #endregion
    #region Field Names
    public static class Fields
    {
        // Common fields
        public const string Id = "id";
        public const string Name = "name";
        public const string State = "state";
        public const string WriteDate = "write_date";
        public const string CreateDate = "create_date";
        public const string DisplayName = "display_name";
        public const string ClientOrderRef = "client_order_ref";
        
        // Partner fields
        public const string Email = "email";
        public const string Phone = "phone";
        public const string Street = "street";
        public const string Street2 = "street2";
        public const string City = "city";
        public const string Zip = "zip";
        public const string StateId = "state_id";
        public const string CountryId = "country_id";
        public const string CustomerRank = "customer_rank";
        public const string AmazonSync = "amazon_sync";
        public const string AddressType = "type";
        public const string parentId = "parent_id";

        // Product fields
        public const string DefaultCode = "default_code";
        public const string Barcode = "barcode";
        public const string ListPrice = "list_price";
        public const string QtyAvailable = "qty_available";
        public const string StandardPrice = "standard_price";
        
        // Order fields
        public const string DateOrder = "date_order";
        public const string PartnerId = "partner_id";
        public const string PartnerInvoiceId = "partner_invoice_id";
        public const string PartnerShippingId = "partner_shipping_id";
        public const string AmountTotal = "amount_total";
        public const string AmountUntaxed = "amount_untaxed";
        public const string AmountTax = "amount_tax";
        public const string Note = "note";
        public const string Origin = "origin";
        public const string OrderLine = "order_line";
        public const string TaxId = "tax_id";
        public const string AmazonOrderItemId = "amazon_order_item_id";
        public const string ValidityDate = "validity_date";
    }
    #endregion

    #region Default Values
    public static class Defaults
    {
        public const int DefaultLimit = 1000;
        public const int DefaultPageSize = 100;
        public const int DefaultPartnerRank = 1;
        public const int DefaultQuantity = 1;
        public const decimal DefaultPrice = 0m;
        public const string UnknownPartnerName = "Unknown";
        public const string DefaultOrderNote = "Created by Amazon Integration";
        public const string DefaultOrderOrigin = "Amazon";
        public const int DefaultValidityDays = 30;
        public const bool TrueValue = true;
    }
    #endregion
    #region Order Statuses
    public static class OrderStatus
    {
        public const string Draft = "draft";
        public const string Sent = "sent";
        public const string Sale = "sale";
        public const string Done = "done";
        public const string Cancel = "cancel";
        
        // Amazon specific status mappings
        public const string Pending = "pending";
        public const string Unshipped = "unshipped";
        public const string PartiallyShipped = "partiallyshipped";
        public const string Shipped = "shipped";
        public const string Delivered = "delivered";
        public const string Canceled = "canceled";
        public const string Unfulfillable = "unfulfillable";
    }
    #endregion

    #region Date/Time Formats
    public static class DateTimeFormats
    {
        public const string OdooDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        public const string OdooDateFormat = "yyyy-MM-dd";
        public const string AmazonDateTimeFormat = "yyyy-MM-ddTHH:mm:ssZ";
    }
    #endregion

    #region API Constants
    public static class Api
    {
        public const string JsonRpcEndpoint = "jsonrpc";
        public const string Result = "result";
        public const string JsonRpcVersion = "2.0";
        public const string MethodCall = "call";
        public const string MethodSearchRead = "search_read";
        public const string MethodCreate = "create";
        public const string MethodWrite = "write";
        public const string MethodUnlink = "unlink";
        public const string MethodSearch = "search";
        public const string MethodRead = "read";
        public const string MethodFieldsGet = "fields_get";
        public const string MethodNameSearch = "name_search";
        
        // Common domain operators
        public const string DomainAnd = "&";
        public const string DomainOr = "|";
        public const string DomainNot = "!";
        public const string DomainIn = "in";
        public const string DomainNotIn = "not in";
        public const string DomainEqual = "=";
        public const string DomainNotEqual = "!=";
        public const string DomainGreaterThan = ">";
        public const string DomainLessThan = "<";
        public const string DomainGreaterEqual = ">=";
        public const string DomainLessEqual = "<=";
        public const string DomainLike = "like";
        public const string DomainILike = "ilike";
        public const string DomainNotLike = "not like";
        public const string DomainNotILike = "not ilike";
    }
    #endregion
}
