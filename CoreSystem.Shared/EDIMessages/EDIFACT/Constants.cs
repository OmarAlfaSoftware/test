
// Constants/CommonQualifiers.cs
public static class CommonQualifiers
{
    // Currency Qualifiers
    /// <summary>
    /// The currency applicable to amounts stated. It may have to be converted.
    /// </summary>
    public const string REFERNCE_CURRENCY = "2";
    // Address Qualifiers
    public const string BUYER = "BY";
    public const string SUPPLIER = "SU";
    public const string DELIVERY_PARTY = "DP";
    public const string INVOICE_PARTY = "IV";
    public const string PAYER = "PR";
    public const string ULTIMATE_CONSIGNEE = "UC";
    public const string CARRIER = "CA";

    // Reference Qualifiers
    public const string ORDER_NUMBER = "ON";
    public const string PURCHASE_ORDER_REFERENCE = "POR";
    public const string DESPATCH_ADVICE = "DM";
    public const string ORGANIZATION_ID = "ORGID";
    public const string DELIVERY_NOTE_NUMBER = "DQ";
    public const string DESPATCH_ADVICE_NUMBER = "AAK";
    public const string SHIPMENT_ID = "SRN";

    // Date Qualifiers
    public const string DOCUMENT_DATE = "137";
    public const string PAYMENT_DUE_DATE = "140";
    public const string DELIVERY_DATE = "2";
    public const string MESSAGE_DATE = "35";
    public const string DESPATCH_DATE = "11";
    public const string ESTIMATED_DELIVERY_DATE = "17";

    // Item Number Qualifiers
    public const string INTERNAL_ITEM_NUMBER = "IN";
    public const string SUPPLIER_ITEM_NUMBER = "SA";
    public const string SUPPLIER_VERSION_NUMBER = "SVR";
    public const string EAN_NUMBER = "EN";
    public const string GTIN = "SRV";

    // Contact Qualifiers
    public const string TELEPHONE = "TE";
    public const string TELEFAX = "TF";
    public const string EMAIL = "EM";

    // Units of Measure
    public const string PIECES = "PCE";
    public const string EACH = "EA";
    public const string LITER = "LTR";
    public const string KILOGRAM = "KGM";
    public const string GRAM = "GRM";
    public const string METER = "MTR";
    public const string CENTIMETER = "CMT";
    public const string CUBIC_METER = "MTQ";

    // Additional Data Qualifiers
    public const string ADDITIONAL_DATA_ELEMENT = "ADE";
    public const string ILN_NUMBER = "ILNNR";
}

// Constants/OrdersQualifiers.cs
public static class OrdersQualifiers
{
    // Quantity Qualifiers
    public const string ORDERED_QUANTITY = "21";
    public const string DELIVERED_QUANTITY = "113";
    public const string Out_of_Inventory_quantity = "217";

    // Amount Qualifiers
    public const string LINE_ITEM_AMOUNT = "203";
    public const string UNIT_PRICE = "AAA";
    public const string GROSS_PRICE = "AAB";
    public const string NET_LINE_AMOUNT = "66";
    public const string TOTAL_LINE_ITEMS_AMOUNT_INCLUDE_TAX = "79";
    public const string TAX_AMOUNT = "124";
    public const string TAXABLE_AMOUNT = "125";


    // Allowance/Charge Qualifiers
    public const string CHARGE = "C";
    public const string ALLOWANCE = "A";
}

// Constants/DesadvQualifiers.cs
public static class DesadvQualifiers
{
    // Quantity Qualifiers
    public const string DESPATCH_QUANTITY = "12";
    public const string DELIVERED_QUANTITY = "113";
    public const string BACK_ORDER_QUANTITY = "83";

    // Packaging Types
    public const string PALLET = "PAL";
    public const string CARTON = "CT";
    public const string BOX = "BX";
}
