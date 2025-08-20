
// Invoic/EdifactInvoicMessage.cs
using System.Text.Json.Serialization;

public class EdifactInvoicMessage
{
    [JsonPropertyName("SEEINVOIC")]
    public SeeInvoicRoot SeeInvoic { get; set; }
}

// Invoic/SeeInvoicRoot.cs
public class SeeInvoicRoot
{
    [JsonPropertyName("SEE_AG")]
    public SeeAgHeader SeeAg { get; set; }

    [JsonPropertyName("CNT")]
    public List<InvoicContentSection> Contents { get; set; }
}

// Invoic/InvoicContentSection.cs
public class InvoicContentSection
{
    [JsonPropertyName("IC")]
    public InterchangeControl InterchangeControl { get; set; }

    [JsonPropertyName("GRP")]
    public List<InvoicGroupSection> Groups { get; set; }
}

// Invoic/InvoicGroupSection.cs
public class InvoicGroupSection
{
    [JsonPropertyName("MSG")]
    public List<InvoicMessageSection> Messages { get; set; }
    [JsonPropertyName("SUMMARY")]
    public InvoicSummarySection Summary { get; set; }
}

// Invoic/InvoicMessageSection.cs
public class InvoicMessageSection
{
    [JsonPropertyName("ME")]
    public MessageEnvelope MessageEnvelope { get; set; }

    [JsonPropertyName("ADD")]
    public List<AddressInfo> Addresses { get; set; }
    [JsonPropertyName("REF")]
    public List<ReferenceInfo> Reference { get; set; }
    [JsonPropertyName("TXT")]
    public List<TextInfo> Texts { get; set; }
    [JsonPropertyName("DATE")]
    public List<DateInfo> Dates { get; set; }
    [JsonPropertyName("CURRENCY")]
    public List<CurrencyInfo> Currencies { get; set; }

    [JsonPropertyName("TAX")]
    /// <summary>
    /// currently assuming that all items have the same tax details
    /// </summary>
    /// <remarks>
    /// If this assumption is incorrect, we may need to adjust the structure to accommodate multiple tax details per item.
    /// </remarks>
    public List<TaxDetail> Tax { get; set; }

    [JsonPropertyName("TERMS_OF_PAYMENT")]
    public List<TermsOfPayment> TermsOfPayment { get; set; }

    [JsonPropertyName("AMOUNT")]
    public List<AmountDetail> Amounts { get; set; }

    [JsonPropertyName("ITEM")]
    public List<InvoicItemInfo> Items { get; set; }
}
public class InvoicSummarySection
{
    [JsonPropertyName("AMOUNT")]
    public List<AmountDetail> Amounts { get; set; }

    [JsonPropertyName("TAX")]
    public List<InvoicTax> Tax { get; set; }
}
public class InvoicTax
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("TAX_PERCENTAGE")]
    public string TaxPercentage { get; set; }

    [JsonPropertyName("AMOUNT")]
    public List<AmountDetail> Amounts { get; set; }

}


// Invoic/InvoicItemInfo.cs
public class InvoicItemInfo
{
    [JsonPropertyName("ITEM_POS")]
    public ItemPosition ItemPosition { get; set; }

    [JsonPropertyName("ITEM_NUMBER")]
    public List<InvoicItemNumber> ItemNumbers { get; set; }

    [JsonPropertyName("QTY")]
    public List<QuantityInfo> Quantity { get; set; }
    [JsonPropertyName("AMOUNT")]
    public List<AmountDetail> Amount { get; set; }

    [JsonPropertyName("REF")]
    public List<ReferenceInfo> References { get; set; }

    [JsonPropertyName("DATE")]
    public List<DateInfo> Date { get; set; }

    [JsonPropertyName("TAX")]
    public List<TaxDetail> Tax { get; set; }
    [JsonPropertyName("PRI")]
    public List<PriceInfo> Prices { get; set; }

}


public class InvoicItemNumber
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("NUMBER")]
    public string ItemNumberValue { get; set; }
}
// Invoic/InvoicTransportDetails.cs
public class InvoicTransportDetails
{
    [JsonPropertyName("CARRIER")]
    public CarrierInfo Carrier { get; set; }

    [JsonPropertyName("TRANSPORT_MODE")]
    public string TransportMode { get; set; }

    [JsonPropertyName("TRACKING_NUMBER")]
    public string TrackingNumber { get; set; }

    [JsonPropertyName("ADDITIONAL_DETAILS")]
    public InvoicTransportAdditionalDetails AdditionalDetails { get; set; }
}


// Invoic/InvoicTransportAdditionalDetails.cs
public class InvoicTransportAdditionalDetails
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("DETAILS")]
    public string Details { get; set; }
}
