
using CoreSystem.Shared.DTOs;

public class MPCustomerDTO
{
    public string CustomerNumber { get; set; } = string.Empty;
    public int? kAccountMarketplaceId { get; set; }
    public int? kMarketplaceId { get; set; }
    public DateTime? BirthDate { get; set; }

    public string Name { get; set; }
    public string CompanyName { get; set; }
    public string VatNumber { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Mobile { get; set; }
    public string Street { get; set; }
    public string Street2 { get; set; }
    public string City { get; set; }
    public string ZipCode { get; set; }
    public string CountryName { get; set; }
    public string CountryCode { get; set; }
    public string CurrencyName { get; set; }
    public string CompanyType { get; set; } // person/company
    public string Language { get; set; }
    public string Website { get; set; }
    public DateTime? CreatedOn { get; set; }



    public MPCustomerAddressDto Address { get; set; }
    public MPCustomerGroupDto CustomerGroupName { get; set; }
}

