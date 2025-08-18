
// Desadv/EdifactDesadvMessage.cs
using System.Text.Json.Serialization;

public class EdifactDesadvMessage
{
    [JsonPropertyName("SEEDESADV")]
    public SeeDesadvRoot SeeDesadv { get; set; }
}

// Desadv/SeeDesadvRoot.cs
public class SeeDesadvRoot
{
    [JsonPropertyName("SEE_AG")]
    public SeeAgHeader SeeAg { get; set; }

    [JsonPropertyName("CNT")]
    public List<DesadvContentSection> Contents { get; set; }
}

// Desadv/DesadvContentSection.cs
public class DesadvContentSection
{
    [JsonPropertyName("IC")]
    public InterchangeControl InterchangeControl { get; set; }

    [JsonPropertyName("GRP")]
    public List<DesadvGroupSection> Groups { get; set; }
}

// Desadv/DesadvGroupSection.cs
public class DesadvGroupSection
{
    [JsonPropertyName("MSG")]
    public List<DesadvMessageSection> Messages { get; set; }
}

// Desadv/DesadvMessageSection.cs
public class DesadvMessageSection
{
    [JsonPropertyName("ME")]
    public MessageEnvelope MessageEnvelope { get; set; }

    [JsonPropertyName("ADD")]
    public List<AddressInfo> Addresses { get; set; }

    [JsonPropertyName("ASN")]
    public List<AdvancedShippingNotice> AdvancedShippingNotice { get; set; }
}

// Desadv/AdvancedShippingNotice.cs
public class AdvancedShippingNotice
{
    [JsonPropertyName("REF")]
    public List<ReferenceInfo> References { get; set; }

    [JsonPropertyName("DATE")]
    public List<DateInfo> Dates { get; set; }

    [JsonPropertyName("ITEM")]
    public List<DesadvItemInfo> Items { get; set; }

    [JsonPropertyName("TRANSPORT_DETAILS")]
    public DesadvTransportDetails TransportDetails { get; set; }

    [JsonPropertyName("CURRENCY")]
    public CurrencyInfo Currency { get; set; }
}

// Desadv/DesadvItemInfo.cs
public class DesadvItemInfo
{
    [JsonPropertyName("ITEM_POS")]
    public ItemPosition ItemPosition { get; set; }

    [JsonPropertyName("ITEM_NUMBER")]
    public List<ItemNumber> ItemNumbers { get; set; }

    [JsonPropertyName("WEIGHT_AND_VOLUME")]
    public WeightAndVolumeInfo WeightAndVolume { get; set; }

    [JsonPropertyName("QTY")]
    public List<QuantityInfo> Quantity { get; set; }

    [JsonPropertyName("PAC")]
    public PackagingInfo Packaging { get; set; }

}

// Desadv/WeightAndVolumeInfo.cs
public class WeightAndVolumeInfo
{
    [JsonPropertyName("NET_WEIGHT")]
    public string NetWeight { get; set; }

    [JsonPropertyName("GROSS_WEIGHT")]
    public string GrossWeight { get; set; }

    [JsonPropertyName("UNIT_OF_WEIGHT")]
    public string UnitOfWeight { get; set; }

    [JsonPropertyName("LENGTH")]
    public string Length { get; set; }

    [JsonPropertyName("WIDTH")]
    public string Width { get; set; }

    [JsonPropertyName("HEIGHT")]
    public string Height { get; set; }

    [JsonPropertyName("MEASUREMENT_UNIT")]
    public string MeasurementUnit { get; set; }

    [JsonPropertyName("VOLUME")]
    public string Volume { get; set; }

    [JsonPropertyName("VOLUME_UNIT")]
    public string VolumeUnit { get; set; }
}

// Desadv/PackagingInfo.cs
public class PackagingInfo
{
    [JsonPropertyName("PACKAGE_TYPE")]
    public string PackageType { get; set; }

    [JsonPropertyName("PACKAGE_QUANTITY")]
    public string PackageQuantity { get; set; }

    [JsonPropertyName("PACKAGE_DESCRIPTION")]
    public string PackageDescription { get; set; }

    [JsonPropertyName("SSCC")]
    public string SSCC { get; set; } // Serial Shipping Container Code
}

// Desadv/LotBatchInfo.cs
public class LotBatchInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("LOT_NUMBER")]
    public string LotNumber { get; set; }

    [JsonPropertyName("PRODUCTION_DATE")]
    public string ProductionDate { get; set; }

    [JsonPropertyName("EXPIRY_DATE")]
    public string ExpiryDate { get; set; }
}

// Desadv/SerialNumberInfo.cs
public class SerialNumberInfo
{
    [JsonPropertyName("SERIAL_NUMBER")]
    public string SerialNumber { get; set; }

    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }
}

// Desadv/DesadvTransportDetails.cs
public class DesadvTransportDetails
{
    [JsonPropertyName("CARRIER")]
    public CarrierInfo Carrier { get; set; }

    [JsonPropertyName("TRANSPORT_MODE")]
    public string TransportMode { get; set; }

    [JsonPropertyName("TRACKING_NUMBER")]
    public string TrackingNumber { get; set; }

    [JsonPropertyName("ADDITIONAL_DETAILS")]
    public DesadvTransportAdditionalDetails AdditionalDetails { get; set; }
}

// Desadv/CarrierInfo.cs
public class CarrierInfo
{
    [JsonPropertyName("IDENTIFIER")]
    public string Identifier { get; set; }

    [JsonPropertyName("NAME")]
    public string Name { get; set; }
}

// Desadv/DesadvTransportAdditionalDetails.cs
public class DesadvTransportAdditionalDetails
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("DETAILS")]
    public string Details { get; set; }
}
