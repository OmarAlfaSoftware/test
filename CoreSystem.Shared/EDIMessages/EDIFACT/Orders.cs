// Orders/OrdersMessage.cs
using System.Text.Json.Serialization;

public class OrdersMessage
{
    [JsonPropertyName("SEEDELFOR")]
    public SeedelForRoot SeedelFor { get; set; }
}
public class OrderResponseMessage
{
    [JsonPropertyName("SEEDELFOR")]
    public SeedelForRoot SeedelFor { get; set; }
}





// Orders/SeedelForRoot.cs
public class SeedelForRoot
{
    [JsonPropertyName("SEE_AG")]
    public SeeAgHeader SeeAg { get; set; }

    [JsonPropertyName("CNT")]
    public List<OrdersContentSection> Contents{ get; set; }
}

// Orders/OrdersContentSection.cs
public class OrdersContentSection
{
    [JsonPropertyName("IC")]
    public InterchangeControl InterchangeControl { get; set; }

    [JsonPropertyName("GRP")]
    public List<OrdersGroupSection> Groups { get; set; }
}

// Orders/OrdersGroupSection.cs
public class OrdersGroupSection
{
    [JsonPropertyName("MSG")]
    public List<OrdersMessageSection> Messages { get; set; }
}

// Orders/OrdersMessageSection.cs
public class OrdersMessageSection
{
    [JsonPropertyName("ME")]
    public MessageEnvelope MessageEnvelope { get; set; }

    [JsonPropertyName("ADD")]
    public List<AddressInfo> Addresses { get; set; }

    [JsonPropertyName("REF")]
    public List<ReferenceInfo> References { get; set; }

    [JsonPropertyName("TXT")]
    public List<TextInfo> TextLines { get; set; }

    [JsonPropertyName("DATE")]
    public List<DateInfo> Date { get; set; }

    [JsonPropertyName("CURRENCY")]
    public List<CurrencyInfo> Currency { get; set; }

    [JsonPropertyName("TRANSPORT_DETAILS")]
    public OrdersTransportDetails TransportDetails { get; set; }

    [JsonPropertyName("ITEM")]
    public List<OrdersItemInfo> Items { get; set; }
}

// Orders/OrdersItemInfo.cs
public class OrdersItemInfo
{
    [JsonPropertyName("ITEM_POS")]
    public ItemPosition ItemPosition { get; set; }

    [JsonPropertyName("ITEM_NUMBER")]
    public List<ItemNumber> ItemNumbers { get; set; }

    [JsonPropertyName("QTY")]
    public List<QuantityInfo> Quantity { get; set; }

    [JsonPropertyName("AMOUNT_DETAILS")]
    public List<AmountDetail> AmountDetails { get; set; }

    [JsonPropertyName("REF")]
    public List<ReferenceInfo> References { get; set; }

    [JsonPropertyName("DATE")]
    public List<DateInfo> Date { get; set; }

    [JsonPropertyName("ALLOWANCE_CHARGE")]
    public List<AllowanceCharge> AllowanceCharges { get; set; }

    [JsonPropertyName("SCHEDULE")]
    public List<ScheduleInfo> Schedule { get; set; }
}

// Orders/AllowanceCharge.cs
public class AllowanceCharge
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("SIGN_ALLOWANCE_CHARGE")]
    public string SignAllowanceCharge { get; set; }

    [JsonPropertyName("CONDITION_KEY")]
    public string ConditionKey { get; set; }

    [JsonPropertyName("CONDITION_TEXT")]
    public string ConditionText { get; set; }

    [JsonPropertyName("CONDITION_PERCENTAGE")]
    public string ConditionPercentage { get; set; }

    [JsonPropertyName("AMOUNT_DETAILS")]
    public List<AmountDetail> AmountDetails { get; set; }
}

// Orders/ScheduleInfo.cs
public class ScheduleInfo
{
    [JsonPropertyName("START_DATE")]
    public string StartDate { get; set; }

    [JsonPropertyName("QUANTITY")]
    public string Quantity { get; set; }
}

// Orders/OrdersTransportDetails.cs
public class OrdersTransportDetails
{
    [JsonPropertyName("ADDITIONAL_DETAILS")]
    public List<OrdersTransportAdditionalDetails> AdditionalDetails { get; set; }
}

// Orders/OrdersTransportAdditionalDetails.cs
public class OrdersTransportAdditionalDetails
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("DETAILS")]
    public string Details { get; set; }
}
