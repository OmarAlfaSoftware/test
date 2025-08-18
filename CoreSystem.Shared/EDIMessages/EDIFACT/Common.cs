using System.Text.Json.Serialization;



// Common/SeeAgHeader.cs
public class SeeAgHeader
{
    [JsonPropertyName("@COPYRIGHT")]
    public string Copyright { get; set; }

    [JsonPropertyName("@CREATION_DATE")]
    public string CreationDate { get; set; }

    [JsonPropertyName("@MESSAGE")]
    public string Message { get; set; }
}

// Common/InterchangeControl.cs
public class InterchangeControl
{
    [JsonPropertyName("TRANSMISSION_DATE")]
    public string TransmissionDate { get; set; }

    [JsonPropertyName("TRANSMISSION_TIME")]
    public string TransmissionTime { get; set; }

    [JsonPropertyName("INTERCHANGE_CONTROL_NUMBER")]
    public string InterchangeControlNumber { get; set; }

    [JsonPropertyName("SENDER")]
    public string Sender { get; set; }
    [JsonPropertyName("RECEIVER")]
    public string Receiver { get; set; }

    [JsonPropertyName("SENDER_QUALIFIER")]
    public string SenderQualifier { get; set; }


    [JsonPropertyName("RECEIVER_QUALIFIER")]
    public string ReceiverQualifier { get; set; }

    [JsonPropertyName("SYNTAX_IDENTIFIER")]
    public string SyntaxIdentifier { get; set; }

    [JsonPropertyName("SYNTAX_VERSION")]
    public string SyntaxVersion { get; set; }

    [JsonPropertyName("APPLICATION_REFERENCE")]
    public string ApplicationReference { get; set; }
}

// Common/MessageEnvelope.cs
public class MessageEnvelope
{
    [JsonPropertyName("MESSAGE_NUMBER")]
    public string MessageNumber { get; set; }

    [JsonPropertyName("MESSAGE_TYPE")]
    public string MessageType { get; set; }

    [JsonPropertyName("MESSAGE_TYPE_VERSION")]
    public string MessageTypeVersion { get; set; }

    [JsonPropertyName("MESSAGE_TYPE_RELEASE")]
    public string MessageTypeRelease { get; set; }

    [JsonPropertyName("CONTROLLING_AGENCY")]
    public string ControllingAgency { get; set; }
}

// Common/AddressInfo.cs
public class AddressInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("IDENTIFIER")]
    public string Identifier { get; set; }

    // Orders format
    [JsonPropertyName("PARTY_NAME_1")]
    public string PartyName1 { get; set; }

    [JsonPropertyName("PARTY_NAME_2")]
    public string PartyName2 { get; set; }

    [JsonPropertyName("PARTY_NAME_3")]
    public string PartyName3 { get; set; }

    // DESADV format
    [JsonPropertyName("NAME_1")]
    public string Name1 { get; set; }

    [JsonPropertyName("NAME_2")]
    public string Name2 { get; set; }

    [JsonPropertyName("NAME_3")]
    public string Name3 { get; set; }

    [JsonPropertyName("STREET_1")]
    public string Street1 { get; set; }

    [JsonPropertyName("STREET_2")]
    public string Street2 { get; set; }

    [JsonPropertyName("CITY")]
    public string City { get; set; }

    [JsonPropertyName("POSTAL_CODE")]
    public string PostalCode { get; set; }

    [JsonPropertyName("COUNTRY_CODE")]
    public string CountryCode { get; set; }

    [JsonPropertyName("COUNTRY")]
    public string Country { get; set; }

    [JsonPropertyName("ADDITIONAL_DATA")]
    public object AdditionalData { get; set; } // Can be single object or array

    [JsonPropertyName("CONTACT")]
    public List<ContactInfo> Contact { get; set; }
    [JsonPropertyName("ACCOUNT_INFORMATION")]
    public List<AccountInfo> AccountInfos { get; set; }

    // Helper properties to get the actual name regardless of format
    public string ActualName => PartyName1 ?? Name1;
    public string ActualName2 => PartyName2 ?? Name2;
    public string ActualName3 => PartyName3 ?? Name3;
    public string ActualCountry => CountryCode ?? Country;
}

public class AccountInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }
    [JsonPropertyName("ACCOUNT_NUMBER")]
    public string AccountNumber { get; set; }
    [JsonPropertyName("SWIFT_CODE")]
    public string SwiftCode { get; set; }
    [JsonPropertyName("BANK_NAME")]
    public string BankName { get; set; }
    [JsonPropertyName("ACCOUNT_HOLDER_NAME")]
    public string AccountHolderName { get; set; }
}

// Common/ContactInfo.cs
public class ContactInfo
{
    [JsonPropertyName("PERSON")]
    public string Person { get; set; }
    [JsonPropertyName("CONTACT_NUMBERS")]
    public List<ContactNumber> ContactNumbers { get; set; }
}

// Common/ContactNumber.cs
public class ContactNumber
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("NUMBER")]
    public string Number { get; set; }
}

// Common/AdditionalDataInfo.cs
public class AdditionalDataInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("DATA")]
    public string Data { get; set; }
}

// Common/ReferenceInfo.cs
public class ReferenceInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("REFERENCE")]
    public string Reference { get; set; }

    [JsonPropertyName("REFERENCE_DATE")]
    public string ReferenceDate { get; set; }

    [JsonPropertyName("ADDITIONAL_INFO")]
    public string AdditionalInfo { get; set; }
}

// Common/DateInfo.cs
public class DateInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("DATE")]
    public string Date { get; set; }

    [JsonPropertyName("TIME")]
    public string Time { get; set; }
}

// Common/ItemPosition.cs
public class ItemPosition
{
    [JsonPropertyName("LINE_ITEM_NUMBER")]
    public string LineItemNumber { get; set; }

    [JsonPropertyName("ITEM_DESCRIPTION")]
    public List<string> ItemDescription { get; set; }
}

// Common/ItemNumber.cs
public class ItemNumber
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("ITEM_NUMBER")]
    public string ItemNumberValue { get; set; }
}

// Common/QuantityInfo.cs
public class QuantityInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("QUANTITY")]
    public string Quantity { get; set; }

    [JsonPropertyName("QUANTITY_UNIT")]
    public string QuantityUnit { get; set; }
}

// Common/AmountDetail.cs
public class AmountDetail
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("AMOUNT")]
    public string Amount { get; set; }

    [JsonPropertyName("CURRENCY")]
    public string Currency { get; set; }

    [JsonPropertyName("PRICE_UNIT")]
    public string PriceUnit { get; set; }

    [JsonPropertyName("MEASURE_UNIT_QUALIFIER")]
    public string MeasureUnitQualifier { get; set; }
}

public class PriceInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("PRICE")]
    public string Price { get; set; }

}

// Common/CurrencyInfo.cs
public class CurrencyInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("CURRENCY")]
    public string Currency { get; set; }

    [JsonPropertyName("RATE_OF_EXCHANGE")]
    public string RateOfExchange { get; set; }
}

// Common/TextInfo.cs
public class TextInfo
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }
    [JsonPropertyName("LANGUAGE_CODED")]
    public string LanguageCoded { get; set; }

    [JsonPropertyName("TEXT_LINE")]
    public List<string> TextLines { get; set; }
}
public class TaxDetail
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }
    [JsonPropertyName("TAX_PERCENTAGE")]
    public string TaxPecentage { get; set; }
    [JsonPropertyName("ADDITIONAL_INFO")]
    public string AdditionalInfo { get; set; }
}
public class TermsOfPayment
{
    [JsonPropertyName("QUALIFIER")]
    public string Qualifier { get; set; }

    [JsonPropertyName("DATE")]
    public List<DateInfo> Dates { get; set; }

}
