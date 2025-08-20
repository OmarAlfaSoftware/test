using AutoMapper;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.DTOs.Marketplace;
using CoreSystem.Shared.DTOs.Odoo;
using CoreSystem.Shared.MarketplacesDtos;
using System.Text.Json;
namespace CoreSystem.BL.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<tProduct, ProductDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.kProductId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                .ForMember(dest => dest.Sku, opt => opt.MapFrom(src => src.sSku))
                .ForMember(dest => dest.NetPrice, opt => opt.MapFrom(src => src.dNetprice ?? 0.00))
                .ForMember(dest => dest.GTIN, opt => opt.MapFrom(src => src.sGTIN))
                .ForMember(dest => dest.MPN, opt => opt.MapFrom(src => src.sMPN))
                .ForMember(dest => dest.ASIN, opt => opt.MapFrom(src => src.sASIN))
                .ForMember(dest => dest.UPC, opt => opt.MapFrom(src => src.sUPC))
                .ForMember(dest => dest.ISBN, opt => opt.MapFrom(src => src.sISBN ?? string.Empty))
                .ForMember(dest => dest.TaricCode, opt => opt.MapFrom(src => src.sTaricCode))
                .ForMember(dest => dest.OriginCountry, opt => opt.MapFrom(src => src.sOriginCountry))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.kOdooReference))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.bEnabled ?? false))
                .ForMember(dest => dest.StockEnabled, opt => opt.MapFrom(src => src.bStockEnabled ?? false))
                .ForMember(dest => dest.VatTypeId, opt => opt.MapFrom(src => src.kVatType ?? 0))
                .ForMember(dest => dest.ConditionId, opt => opt.MapFrom(src => src.kConditionId ?? 0))
                .ForMember(dest => dest.ConditionName, opt => opt.MapFrom(src => src.kCondition.sConditionName ?? string.Empty))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.dWeight ?? 0))
                .ForMember(dest => dest.PackedWeight, opt => opt.MapFrom(src => src.dPackedWeight ?? 0))
                .ForMember(dest => dest.Length, opt => opt.MapFrom(src => src.dLength ?? 0))
                .ForMember(dest => dest.Width, opt => opt.MapFrom(src => src.dWidth ?? 0))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.tProductVariants.Sum(s => s.Quantity)))
                .ForMember(dest => dest.HandlingTime, opt => opt.MapFrom(src => src.iHandlingTime ?? 0))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.sName ?? string.Empty))
                .ForMember(dest => dest.ManufacturerId, opt => opt.MapFrom(src => src.kManufacturerId ?? 0))
                .ForMember(dest => dest.ManufacturerName, opt => opt.MapFrom(src => src.kManufacturer.sName ?? string.Empty))
                .ForMember(dest => dest.ResponsiblePersonGPSRId, opt => opt.MapFrom(src => src.kResponsiblePersonGPSRId ?? 0))
                .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sSalutation ?? string.Empty))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sTitle ?? string.Empty))
                .ForMember(dest => dest.Forename, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sForename ?? string.Empty))
                .ForMember(dest => dest.Surename, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sSurename ?? string.Empty))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sCompanyName ?? string.Empty))
                .ForMember(dest => dest.CompanyNameAddition, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sCompanyNameAddition ?? string.Empty))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sStreet ?? string.Empty))
                .ForMember(dest => dest.Housenumber, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sHousenumber ?? string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sCity ?? string.Empty))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sState ?? string.Empty))
                .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sZipCode ?? string.Empty))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sCountry ?? string.Empty))
                .ForMember(dest => dest.AddressAddition, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sAdressAddition ?? string.Empty))
                .ForMember(dest => dest.Phonenumber, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sPhonenumber ?? string.Empty))
                .ForMember(dest => dest.Mobilephonenumber, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sMobilephonenumber ?? string.Empty))
                .ForMember(dest => dest.Faxnumber, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sFaxnumber ?? string.Empty))
                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sEmailAddress ?? string.Empty))
                .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.kResponsiblePersonGPSR.sWebsite ?? string.Empty))
                .ForMember(dest => dest.SalesChannelProductMappingId, opt => opt.MapFrom(src => src.kSalesChannelProductMappingId ?? 0))
                .ForMember(dest => dest.SurchargeAmount, opt => opt.MapFrom(src => src.kSalesChannelProductMapping.dSurchargeAmount ?? 0.00))
                .ForMember(dest => dest.SurchargeType, opt => opt.MapFrom(src => src.kSalesChannelProductMapping.iSurchargeType ?? 0))
                .ForMember(dest => dest.SupplierId, opt => opt.MapFrom(src => src.kSupplierId ?? 0))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(src => src.kMarketplaceAccountId ?? 0))
                .ForMember(d => d.Variants, opt => opt.Ignore()) // we set it manually
                .AfterMap((src, dest) =>
                {
                    dest.Variants = src.tProductVariants
                        .Where(v => v != null)
                        .Select(v => new VariantDto
                        {
                            Id = v.Id,
                            Sku = v.SKU,
                            Barcode = v.Barcode,
                            NetPrice = v.Price,
                            Quantity = v.Quantity,
                            Name = v.Name,
                            Attributes = v.tVariant_Attributes?
                                .Where(attr => attr.AttributeValue != null && attr.AttributeValue.kAttribue != null)
                                .ToDictionary(
                                    attr => attr.AttributeValue.kAttribue.sName,
                                    attr => attr.AttributeValue.sValue)
                        }).ToList();
                });



            CreateMap<Invoice, InvoiceDto>().ReverseMap();

            CreateMap<ProductDTO, tProduct>()
                .ForMember(dest => dest.kProductId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.sSku, opt => opt.MapFrom(src => src.Sku))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.dNetprice, opt => opt.MapFrom(src => src.NetPrice))
                .ForMember(dest => dest.kVatType, opt => opt.MapFrom(src => src.VatTypeId))
                .ForMember(dest => dest.kOdooReference, opt => opt.MapFrom(src => src.OdooId))
                .ForMember(dest => dest.bAvailableInOdoo, opt => opt.MapFrom(src => src.OdooId.HasValue && src.OdooId.Value > 0))
                .ForMember(dest => dest.kManufacturerId, opt => opt.MapFrom(src => src.ManufacturerId > 0 ? src.ManufacturerId : (int?)null))
                .ForMember(dest => dest.kSupplierId, opt => opt.MapFrom(src => src.SupplierId > 0 ? src.SupplierId : (int?)null))
                .ForMember(dest => dest.kResponsiblePersonGPSRId, opt => opt.MapFrom(src => src.ResponsiblePersonGPSRId > 0 ? src.ResponsiblePersonGPSRId : (int?)null))
                .ForMember(dest => dest.kSalesChannelProductMappingId, opt => opt.MapFrom(src => src.SalesChannelProductMappingId > 0 ? src.SalesChannelProductMappingId : (int?)null))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId > 0 ? src.CategoryId : (int?)null))
                .ForMember(dest => dest.kConditionId, opt => opt.MapFrom(src => src.ConditionId > 0 ? src.ConditionId : (int?)null));





            CreateMap<VariantDto, tProductVariant>()
                .ForMember(d => d.SKU, c => c.MapFrom(s => s.Sku))
                .ForMember(d => d.Id, c => c.MapFrom(s => s.Id))
                .ForMember(d => d.Barcode, c => c.MapFrom(s => s.Barcode))
                .ForMember(d => d.Price, c => c.MapFrom(s => s.NetPrice))
                .ForMember(d => d.Quantity, c => c.MapFrom(s => s.Quantity))
                .ForMember(d => d.Product_Id, c => c.Ignore())   // set after insert

                // Name example:  "Color=Red,Size=L"
                .ForMember(d => d.Name,
                            c => c.MapFrom(s => string.Join(',',
                                                s.Attributes.Select(a => $"{a.Key}={a.Value}"))));


            CreateMap<tProductVariant, VariantDto>()
                .ForMember(d => d.Sku, c => c.MapFrom(s => s.SKU))
                .ForMember(d => d.Id, c => c.MapFrom(s => s.Id))
                .ForMember(d => d.Barcode, c => c.MapFrom(s => s.Barcode))
                .ForMember(d => d.NetPrice, c => c.MapFrom(s => s.Price))
                .ForMember(d => d.Quantity, c => c.MapFrom(s => s.Quantity));

                //// Parse Name string back to Attributes dictionary
                //.ForMember(d => d.Attributes,
                //    c => c.MapFrom(s =>
                //        string.IsNullOrEmpty(s.Name)
                //            ? new Dictionary<string, string>()
                //            : s.Name.Split(',')
                //                .Select(part => part.Split('='))
                //                .Where(parts => parts.Length == 2)
                //                .ToDictionary(parts => parts[0].Trim(), parts => parts[1].Trim())));


            CreateMap<KeyValuePair<string, string>, tVariant_Attribute>()
                .ForMember(d => d.AttributeValueId, opt => opt.Ignore())  // optional, set if you have an int
                .ForPath(d => d.AttributeValue.sValue, opt => opt.MapFrom(s => s.Value))
                .ForMember(d => d.variant_id, opt => opt.Ignore());
            CreateMap<ProductDTO, ResponsiblePersonGPSRDto>();
            CreateMap<ProductDTO, SalesChannelProductMappingDto>();
            CreateMap<ProductDTO, ManufacturerDto>();
            CreateMap<ProductDTO, ConditionDto>();
            CreateMap<ProductDTO, AttributeGroupDto>()
                .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.AttributeGroupName));
            CreateMap<ProductDTO, AttributeDto>();
            CreateMap<ProductDTO, ProductStockDTO>();
            CreateMap<ProductDTO, ProductDescriptionDto>();

            CreateMap<ProductStockDTO, tProductStock>()
                 .ForMember(dest => dest.kProductStockId, opt => opt.Ignore());

            CreateMap<tProductStock, ProductStockDTO>()
                .ForMember(dest => dest.ProductStockId, opt => opt.MapFrom(src => src.kProductStockId))
                .ForMember(dest => dest.StockAvailable, opt => opt.MapFrom(src => src.iStockAvailable ?? 0))
                .ForMember(dest => dest.StockInOrders, opt => opt.MapFrom(src => src.iStockInOrders ?? 0))
                .ForMember(dest => dest.StockInDelivery, opt => opt.MapFrom(src => src.iStockInDelivery ?? 0))
                .ForMember(dest => dest.WarehouseId, opt => opt.MapFrom(src => src.kWarehouseId ?? 0))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.kOdooReference))
                .ForMember(dest => dest.ProductName, opt => opt.Ignore()); // mapped manually in repo

            CreateMap<tResponsiblePersonGPSR, ResponsiblePersonGPSRDto>()
                .ForMember(dest => dest.ResponsiblePersonGPSRId, opt => opt.MapFrom(src => src.kResponsiblePersonGPSRId))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.sCompanyName))
                .ForMember(dest => dest.CompanyNameAddition, opt => opt.MapFrom(src => src.sCompanyNameAddition))
                .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.sSalutation))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.sTitle))
                .ForMember(dest => dest.Forename, opt => opt.MapFrom(src => src.sForename))
                .ForMember(dest => dest.Surename, opt => opt.MapFrom(src => src.sSurename))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.sStreet))
                .ForMember(dest => dest.Housenumber, opt => opt.MapFrom(src => src.sHousenumber))
                .ForMember(dest => dest.AdressAddition, opt => opt.MapFrom(src => src.sAdressAddition))
                .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(src => src.sZipCode))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.sCity))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.sCountry))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.sState))
                .ForMember(dest => dest.Phonenumber, opt => opt.MapFrom(src => src.sPhonenumber))
                .ForMember(dest => dest.Mobilephonenumber, opt => opt.MapFrom(src => src.sMobilephonenumber))
                .ForMember(dest => dest.Faxnumber, opt => opt.MapFrom(src => src.sFaxnumber))
                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.sEmailAddress))
                .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.sWebsite));

            CreateMap<ResponsiblePersonGPSRDto, tResponsiblePersonGPSR>()
                .ForMember(dest => dest.kResponsiblePersonGPSRId, opt => opt.MapFrom(src => src.ResponsiblePersonGPSRId))
                .ForMember(dest => dest.sCompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dest => dest.sCompanyNameAddition, opt => opt.MapFrom(src => src.CompanyNameAddition))
                .ForMember(dest => dest.sSalutation, opt => opt.MapFrom(src => src.Salutation))
                .ForMember(dest => dest.sTitle, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.sForename, opt => opt.MapFrom(src => src.Forename))
                .ForMember(dest => dest.sSurename, opt => opt.MapFrom(src => src.Surename))
                .ForMember(dest => dest.sStreet, opt => opt.MapFrom(src => src.Street))
                .ForMember(dest => dest.sHousenumber, opt => opt.MapFrom(src => src.Housenumber))
                .ForMember(dest => dest.sAdressAddition, opt => opt.MapFrom(src => src.AdressAddition))
                .ForMember(dest => dest.sZipCode, opt => opt.MapFrom(src => src.ZipCode))
                .ForMember(dest => dest.sCity, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.sCountry, opt => opt.MapFrom(src => src.Country))
                .ForMember(dest => dest.sState, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.sPhonenumber, opt => opt.MapFrom(src => src.Phonenumber))
                .ForMember(dest => dest.sMobilephonenumber, opt => opt.MapFrom(src => src.Mobilephonenumber))
                .ForMember(dest => dest.sFaxnumber, opt => opt.MapFrom(src => src.Faxnumber))
                .ForMember(dest => dest.sEmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.sWebsite, opt => opt.MapFrom(src => src.Website));


            CreateMap<tSalesChannelProductMapping, SalesChannelProductMappingDto>()
                .ForMember(dest => dest.SalesChannelProductMappingId, opt => opt.MapFrom(src => src.kSalesChannelProductMappingId))
                .ForMember(dest => dest.MarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId ?? 0))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.bEnabled ?? false))
                .ForMember(dest => dest.SurchargeType, opt => opt.MapFrom(src => src.iSurchargeType ?? 0))
                .ForMember(dest => dest.SurchargeAmount, opt => opt.MapFrom(src => src.dSurchargeAmount ?? 0));

            CreateMap<SalesChannelProductMappingDto, tSalesChannelProductMapping>()
                .ForMember(dest => dest.kSalesChannelProductMappingId, opt => opt.MapFrom(src => src.SalesChannelProductMappingId))
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => (int?)src.MarketplaceId))
                .ForMember(dest => dest.bEnabled, opt => opt.MapFrom(src => (bool?)src.Enabled))
                .ForMember(dest => dest.iSurchargeType, opt => opt.MapFrom(src => (int?)src.SurchargeType))
                .ForMember(dest => dest.dSurchargeAmount, opt => opt.MapFrom(src => (double?)src.SurchargeAmount));

            CreateMap<tShippingPackage, ShippingPackageDTO>()
                .ForMember(dest => dest.ShippingMethodId, opt => opt.MapFrom(src => src.kShippingMethodId ?? 0))
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.kOrderId ?? 0))
                .ForMember(dest => dest.TrackingNumber, opt => opt.MapFrom(src => src.sTrackingNumber))
                .ForMember(dest => dest.PackageWeight, opt => opt.MapFrom(src => src.dPackageWeight ?? 0))
                .ForMember(dest => dest.CreationTime, opt => opt.MapFrom(src => src.dCreationTime ?? DateTime.Now))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.kShippingPackageId));

            CreateMap<ShippingPackageDTO, tShippingPackage>()
                .ForMember(dest => dest.kShippingMethodId, opt => opt.MapFrom(src => src.ShippingMethodId))
                .ForMember(dest => dest.kOrderId, opt => opt.MapFrom(src => src.OrderId))
                .ForMember(dest => dest.sTrackingNumber, opt => opt.MapFrom(src => src.TrackingNumber))
                .ForMember(dest => dest.dPackageWeight, opt => opt.MapFrom(src => src.PackageWeight))
                .ForMember(dest => dest.dCreationTime, opt => opt.MapFrom(src => src.CreationTime))
                .ForMember(dest => dest.kShippingPackageId, opt => opt.MapFrom(src => src.Id));
            CreateMap<tProductStock, ProductStockDTO>()
                .ForMember(dest => dest.ProductStockId, opt => opt.MapFrom(src => src.kProductStockId))
                .ForMember(dest => dest.StockAvailable, opt => opt.MapFrom(src => src.iStockAvailable ?? 0))
                .ForMember(dest => dest.StockInOrders, opt => opt.MapFrom(src => src.iStockInOrders ?? 0))
                .ForMember(dest => dest.StockInDelivery, opt => opt.MapFrom(src => src.iStockInDelivery ?? 0))
                .ForMember(dest => dest.WarehouseId, opt => opt.MapFrom(src => src.kWarehouseId ?? 0))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.kOdooReference ?? 0))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.kProductVariant != null ? src.kProductVariant.Name : string.Empty));

            CreateMap<ProductStockDTO, tProductStock>()
                .ForMember(dest => dest.kProductStockId, opt => opt.MapFrom(src => src.ProductStockId))
                .ForMember(dest => dest.iStockAvailable, opt => opt.MapFrom(src => src.StockAvailable))
                .ForMember(dest => dest.iStockInOrders, opt => opt.MapFrom(src => src.StockInOrders))
                .ForMember(dest => dest.iStockInDelivery, opt => opt.MapFrom(src => src.StockInDelivery))
                .ForMember(dest => dest.kWarehouseId, opt => opt.MapFrom(src => src.WarehouseId))
                .ForMember(dest => dest.kOdooReference, opt => opt.MapFrom(src => src.OdooId));

            CreateMap<tSupplier, SupplierDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.kSupplierId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.iSupplierStock))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.dSupplierPrice))
                .ForMember(dest => dest.MinPurchaseQty, opt => opt.MapFrom(src => src.iMinPurchaseQuantity))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.kOdooReference));

            CreateMap<SupplierDTO, tSupplier>()
                .ForMember(dest => dest.kSupplierId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.iSupplierStock, opt => opt.MapFrom(src => src.Stock))
                .ForMember(dest => dest.dSupplierPrice, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.iMinPurchaseQuantity, opt => opt.MapFrom(src => src.MinPurchaseQty))
                .ForMember(dest => dest.kOdooReference, opt => opt.MapFrom(src => src.OdooId));
            CreateMap<tVatType, VatTypeDto>()
                .ForMember(dest => dest.VatType, opt => opt.MapFrom(src => src.kVatType))
                .ForMember(dest => dest.VatName, opt => opt.MapFrom(src => src.sVatName))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.dAmount ?? 0));

            CreateMap<VatTypeDto, tVatType>()
                .ForMember(dest => dest.kVatType, opt => opt.MapFrom(src => src.VatType))
                .ForMember(dest => dest.sVatName, opt => opt.MapFrom(src => src.VatName))
                .ForMember(dest => dest.dAmount, opt => opt.MapFrom(src => src.Amount));
            CreateMap<tCustomer, CustomerDTO>()
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.kCustomerId))
                .ForMember(dest => dest.CustomerNumber, opt => opt.MapFrom(src => src.sCustomerNumber))
                .ForMember(dest => dest.kAccountMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceAccountId ?? 0))
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId ?? 0))
                .ForMember(dest => dest.CustomerGroupId, opt => opt.MapFrom(src => src.kCustomerGroupId ?? 0))
                .ForMember(dest => dest.MarketplaceAccountName, opt => opt.MapFrom(src => src.sMarketplaceAccountName))
                .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.dBirthDate))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.kOdooReference ?? 0))
                .ForMember(dest => dest.CustomerGroupName, opt => opt.MapFrom(src => src.kCustomerGroup != null ? src.kCustomerGroup.sName : string.Empty))
                .ForMember(destinationMember => destinationMember.CustomerAddresses, opt => opt.MapFrom(src => src.tCustomerAddresses.Select(a => new CustomerAddressDto
                {
                    CustomerAddressId = a.kCustomerAddressId,
                    AddressType = a.AddressType ?? 0,
                    CompanyName = a.sCompanyName,
                    CompanyAddition = a.sCompanyAddition,
                    Salutation = a.sSalutation,
                    Title = a.sTitle,
                    Forename = a.sForename,
                    Surname = a.sSurname,
                    StreetAndHousenumber = a.sStreetAndHousenumber,
                    AddressAddition = a.sAddressAddition,
                    ZipCode = a.sZipCode,
                    City = a.sCity,
                    Country = a.sCountry,
                    State = a.sState,
                    EmailAddress = a.sEmailAddress,
                    PhoneNumber = a.sPhoneNumber,
                    MobilePhoneNumber = a.sMobilePhoneNumber,
                    FaxNumber = a.sFaxNumber,
                    Website = a.sWebsite ?? string.Empty, // Ensure Website is not null
                    Identifier = a.Identifier ?? string.Empty // Ensure Identifier is not null
                })));

            CreateMap<CustomerDTO, tCustomer>()
                .ForMember(dest => dest.kCustomerId, opt => opt.MapFrom(src => src.CustomerId))
                .ForMember(dest => dest.sCustomerNumber, opt => opt.MapFrom(src => src.CustomerNumber))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(src => src.kAccountMarketplaceId))
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId))
                .ForMember(dest => dest.kCustomerGroupId, opt => opt.MapFrom(src => src.CustomerGroupId))
                .ForMember(dest => dest.sMarketplaceAccountName, opt => opt.MapFrom(src => src.MarketplaceAccountName))
                .ForMember(dest => dest.dBirthDate, opt => opt.MapFrom(src => src.BirthDate))
                .ForMember(dest => dest.kOdooReference, opt => opt.MapFrom(src => src.OdooId))
                .ForMember(dest => dest.kCustomerGroup, opt => opt.Ignore()) // Ignore navigation properties on reverse mapping
                .ForMember(dest => dest.tCustomerAddresses, opt => opt.Ignore()); // You can map this separately if needed
            CreateMap<CustomerDTO, CustomerAddressDto>();
            CreateMap<CustomerAddressDto, CustomerDTO>();
            CreateMap<MPCustomerAddressDto, tCustomerAddress>()
                .ForMember(dest => dest.kCustomerAddressId, opt => opt.Ignore())
                .ForMember(dest => dest.kCustomerId, opt => opt.Ignore())
                .ForMember(dest => dest.AddressType, opt => opt.MapFrom(src => src.AddressType))
                .ForMember(dest => dest.sCompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dest => dest.sCompanyAddition, opt => opt.MapFrom(src => src.CompanyAddition))
                .ForMember(dest => dest.sSalutation, opt => opt.MapFrom(src => src.Salutation))
                .ForMember(dest => dest.sTitle, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.sForename, opt => opt.MapFrom(src => src.Forename))
                .ForMember(dest => dest.sSurname, opt => opt.MapFrom(src => src.Surname))
                .ForMember(dest => dest.sStreetAndHousenumber, opt => opt.MapFrom(src => src.StreetAndHousenumber))
                .ForMember(dest => dest.sAddressAddition, opt => opt.MapFrom(src => src.AddressAddition))
                .ForMember(dest => dest.sZipCode, opt => opt.MapFrom(src => src.ZipCode))
                .ForMember(dest => dest.sCity, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.sCountry, opt => opt.MapFrom(src => src.Country))
                .ForMember(dest => dest.sState, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.sEmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.sPhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.sMobilePhoneNumber, opt => opt.MapFrom(src => src.MobilePhoneNumber))
                .ForMember(dest => dest.sFaxNumber, opt => opt.MapFrom(src => src.FaxNumber))
                .ForMember(dest => dest.Identifier, opt => opt.MapFrom(src => src.Identifier))
                .ForMember(dest => dest.sWebsite, opt => opt.MapFrom(src => src.Website));

            CreateMap<MPCustomerDTO, tCustomer>()
                .ForMember(dest => dest.sCustomerNumber, opt => opt.MapFrom(src => src.CustomerNumber))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(src => src.kAccountMarketplaceId))
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId))
                .ForMember(dest => dest.dBirthDate, opt => opt.MapFrom(src => src.BirthDate));

            CreateMap<ShopifyProductDto, ProductDTO>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Sku, opt => opt.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.NetPrice, opt => opt.MapFrom(src => ParsePrice(src.Variants.FirstOrDefault().Price)))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Variants.FirstOrDefault().InventoryQuantity))
                .ForMember(dest => dest.GTIN, opt => opt.MapFrom(src => src.Variants.FirstOrDefault().Barcode ?? ""))
                .ForMember(dest => dest.ShortDescription, opt => opt.MapFrom(src => src.BodyHtml ?? ""))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.BodyHtml ?? ""))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(_ => "Imported via Shopify"))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title ?? ""))
                .ForMember(dest => dest.OriginCountry, opt => opt.MapFrom(_ => "DE"))
                .ForMember(dest => dest.KWarehouseId, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.SupplierId, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.HandlingTime, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.Variants, opt => opt.Ignore());

            //CreateMap<ShopifyVariant, VariantDto>()
            //    .ForMember(d => d.Sku,
            //               c => c.MapFrom(s => s.Sku ?? s.Sku.ToString()))
            //    .ForMember(d => d.Barcode,
            //               c => c.MapFrom(s => s.Barcode ?? string.Empty))
            //    .ForMember(d => d.PriceWithTax,
            //               c => c.MapFrom(s => ParsePrice(s.Price)))
            //    .ForMember(d => d.Quantity,
            //               c => c.MapFrom(s => s.InventoryQuantity))
            //    .ForMember(d => d.Name,
            //               c => c.MapFrom(s => GetTitleFromExtension(s.ExtensionData)))

            //    .ForMember(d => d.Attributes,
            //               c => c.MapFrom(src => BuildAttributeDict(src)));









            CreateMap<(ShopifyVariant, IReadOnlyList<ShopifyOption>), VariantDto>()
               .ForMember(d => d.Sku, c => c.MapFrom(s => s.Item1.Id.ToString()))
               .ForMember(d => d.Barcode, c => c.MapFrom(s => s.Item1.Barcode ?? string.Empty))
               .ForMember(d => d.NetPrice, c => c.MapFrom(s => ParsePrice(s.Item1.Price)))
               .ForMember(d => d.Quantity, c => c.MapFrom(s => s.Item1.InventoryQuantity))
               .ForMember(d => d.Name,
                          c => c.MapFrom(s => GetTitleFromExtension(s.Item1.ExtensionData)))
               .ForMember(d => d.Attributes,
                          c => c.MapFrom(s => BuildAttributeDict(s.Item1, s.Item2)));




            // Kaufland mapping
            CreateMap<KauflandProductWrapper, ProductDTO>()
                .ForMember(dest => dest.Sku, opt => opt.MapFrom(src => src.Unit.Id.ToString()))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Product.Title))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Product.Title))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.Product.Url))
                .ForMember(dest => dest.GTIN, opt => opt.MapFrom(src => src.Product.Gtin))
                .ForMember(dest => dest.SupplierId, opt => opt.MapFrom(src => src.SupplierId))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(_ => 2))
                .ForMember(dest => dest.NetPrice, opt => opt.MapFrom(src => (double)src.Unit.Price))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Unit.Amount))
                .ForMember(dest => dest.OriginCountry, opt => opt.MapFrom(_ => "DE"))
                .ForMember(dest => dest.KWarehouseId, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.HandlingTime, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.ShortDescription, opt => opt.MapFrom(src => src.Product.Title))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(_ => "Imported via Kaufland"))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.OdooId > 0 ? src.OdooId : null));

            // Billing address to customer mapping
            CreateMap<(KauflandProductDto Product, KauflandUnitDto Unit, int CategoryId, int SupplierId, int? OdooId), ProductDTO>()
                .ForMember(dest => dest.Sku, opt => opt.MapFrom(src => src.Unit.Id.ToString()))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Product.Title))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Product.Title))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.Product.Url))
                .ForMember(dest => dest.GTIN, opt => opt.MapFrom(src => src.Product.Gtin))
                .ForMember(dest => dest.SupplierId, opt => opt.MapFrom(src => src.SupplierId))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(_ => 2))
                .ForMember(dest => dest.NetPrice, opt => opt.MapFrom(src => (double)src.Unit.Price))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Unit.Amount))
                .ForMember(dest => dest.OriginCountry, opt => opt.MapFrom(_ => "DE"))
                .ForMember(dest => dest.KWarehouseId, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.HandlingTime, opt => opt.MapFrom(_ => 1))
                .ForMember(dest => dest.ShortDescription, opt => opt.MapFrom(src => src.Product.Title))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(_ => "Imported via Kaufland"))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.OdooId.HasValue && src.OdooId > 0 ? src.OdooId : null));

            CreateMap<BillingAddress, CustomerDTO>()
                .ForMember(dest => dest.CustomerNumber, opt => opt.MapFrom(src => src.Email ?? src.Name))
                //.ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Name))
                //.ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Email))
                //.ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.CustomerGroupId, opt => opt.MapFrom(_ => 1));
            CreateMap<tProductImage, ProductImageDto>()
                .ForMember(dest => dest.ProductImageId, opt => opt.MapFrom(src => src.kProductImageId))
                .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.sImage))
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.iNumber ?? 0));

            // DTO to Entity
            CreateMap<ProductImageDto, tProductImage>()
                .ForMember(dest => dest.kProductImageId, opt => opt.MapFrom(src => src.ProductImageId))
                .ForMember(dest => dest.sImage, opt => opt.MapFrom(src => src.Image))
                .ForMember(dest => dest.iNumber, opt => opt.MapFrom(src => (int?)src.Number));

            CreateMap<tProductImageMapping, ProductImageMappingDto>()
                .ForMember(dest => dest.ProductImageMappingId, opt => opt.MapFrom(src => src.kProductImageMappingId))
                .ForMember(dest => dest.ProductImageId, opt => opt.MapFrom(src => src.kProductImageId ?? 0))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.kProductId ?? 0));

            CreateMap<ProductImageMappingDto, tProductImageMapping>()
                .ForMember(dest => dest.kProductImageMappingId, opt => opt.MapFrom(src => src.ProductImageMappingId))
                .ForMember(dest => dest.kProductImageId, opt => opt.MapFrom(src => src.ProductImageId))
                .ForMember(dest => dest.kProductId, opt => opt.MapFrom(src => src.ProductId));
            CreateMap<tProductDescription, ProductDescriptionDto>()
                .ForMember(dest => dest.ProductDescriptionId, opt => opt.MapFrom(src => src.kProductDescriptionId))
                .ForMember(dest => dest.LanguageId, opt => opt.MapFrom(src => src.kLanguage.kLanguageId))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.kProductId ?? 0))
                .ForMember(dest => dest.ShortDescription, opt => opt.MapFrom(src => src.sShortDescription))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.sDescription));

            CreateMap<ProductDescriptionDto, tProductDescription>()
                .ForMember(dest => dest.kProductDescriptionId, opt => opt.MapFrom(src => src.ProductDescriptionId))
                .ForMember(dest => dest.kLanguageId, opt => opt.MapFrom(src => src.LanguageId))
                .ForMember(dest => dest.kProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.sShortDescription, opt => opt.MapFrom(src => src.ShortDescription))
                .ForMember(dest => dest.sDescription, opt => opt.MapFrom(src => src.Description));

            CreateMap<tProductCategoryMappingMarketplace, ProductCategoryMappingMarketplaceDto>()
                .ForMember(dest => dest.ProductCategoryMappingMarketplacesId, opt => opt.MapFrom(src => src.kProductCategoryMappingMarketplacesId))
                .ForMember(dest => dest.ProductCategoryId, opt => opt.MapFrom(src => src.kProductCategoryId ?? 0))
                .ForMember(dest => dest.MarketplaceCategoryId, opt => opt.MapFrom(src => src.kMarketplaceCategoryId ?? 0));

            CreateMap<ProductCategoryMappingMarketplaceDto, tProductCategoryMappingMarketplace>()
                .ForMember(dest => dest.kProductCategoryMappingMarketplacesId, opt => opt.MapFrom(src => src.ProductCategoryMappingMarketplacesId))
                .ForMember(dest => dest.kProductCategoryId, opt => opt.MapFrom(src => src.ProductCategoryId))
                .ForMember(dest => dest.kMarketplaceCategoryId, opt => opt.MapFrom(src => src.MarketplaceCategoryId));
            CreateMap<tProductAttributeMapping, ProductAttributeMappingDTO>()
                .ForMember(dest => dest.ProductAttributeMappingId, opt => opt.MapFrom(src => src.kProductAttributeMappingId))
                .ForMember(dest => dest.AttributeValueId, opt => opt.MapFrom(src => src.kAttributeValueId ?? 0))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.kProductId ?? 0))
                .ForMember(dest => dest.ValueType, opt => opt.MapFrom(src => src.iValuteType ?? 0));

            CreateMap<ProductAttributeMappingDTO, tProductAttributeMapping>()
                .ForMember(dest => dest.kProductAttributeMappingId, opt => opt.MapFrom(src => src.ProductAttributeMappingId))
                .ForMember(dest => dest.kAttributeValueId, opt => opt.MapFrom(src => src.AttributeValueId))
                .ForMember(dest => dest.kProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.iValuteType, opt => opt.MapFrom(src => src.ValueType));

            CreateMap<tPaymentMethod, PaymentMethodDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.kPaymentMethodId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName));

            CreateMap<PaymentMethodDTO, tPaymentMethod>()
                .ForMember(dest => dest.kPaymentMethodId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name));


            CreateMap<tOrder, OrderDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.kOrderId))
                .ForMember(dest => dest.OrderNumber, opt => opt.MapFrom(src => src.sOrderNumber))
                .ForMember(dest => dest.OrderStatus, opt => opt.MapFrom(src => src.iOrderStatus ?? 0))
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.kCustomer))  // Map the actual customer object here
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.kCustomerId ?? 0))
                .ForMember(dest => dest.CustomerHint, opt => opt.MapFrom(src => src.sCustomerHint))
                .ForMember(dest => dest.InternalHint, opt => opt.MapFrom(src => src.sInternalHint))
                .ForMember(dest => dest.PaymentMethodId, opt => opt.MapFrom(src => src.kPaymentMethodId))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(src => src.kMarketplaceAccountId ?? 0))
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId ?? 0))
                .ForMember(dest => dest.CreationTime, opt => opt.MapFrom(src => src.dCreationTime ?? DateTime.Now))
                .ForMember(dest => dest.ShippingTime, opt => opt.MapFrom(src => src.dShippingTime ?? DateTime.Now))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.kOdooReference ?? 0))
                .ForMember(dest => dest.Positions, opt => opt.MapFrom(src => src.tOrderPositions))
                .ForMember(dest => dest.OrderResponseStatus, opt => opt.MapFrom(src => src.OrderResponseStatus))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.kOrderAddress)) // Map the first address
                .ForMember(dest => dest.OrderStatus, opt => opt.MapFrom(src => src.iOrderStatus));


            CreateMap<OrderDTO, tOrder>()
                .ForMember(dest => dest.kOrderId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.sOrderNumber, opt => opt.MapFrom(src => src.OrderNumber))
                .ForMember(dest => dest.iOrderStatus, opt => opt.MapFrom(src => src.OrderStatus))
                .ForMember(dest => dest.kCustomerId, opt => opt.MapFrom(src => src.CustomerId))
                .ForMember(dest => dest.sCustomerHint, opt => opt.MapFrom(src => src.CustomerHint))
                .ForMember(dest => dest.sInternalHint, opt => opt.MapFrom(src => src.InternalHint))
                .ForMember(dest => dest.kPaymentMethodId, opt => opt.MapFrom(src => src.PaymentMethodId))
                .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(src => src.kMarketplaceAccountId))
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId))
                .ForMember(dest => dest.dCreationTime, opt => opt.MapFrom(src => src.CreationTime))
                .ForMember(dest => dest.dShippingTime, opt => opt.MapFrom(src => src.ShippingTime))
                .ForMember(dest => dest.kOdooReference, opt => opt.MapFrom(src => src.OdooId))
                .ForMember(dest => dest.OrderResponseStatus, opt => opt.MapFrom(src => src.OrderResponseStatus))
                .ForMember(dest => dest.kOrderAddress, opt => opt.MapFrom(src => src.Address)) // Map the first address
                .ForMember(dest => dest.tOrderPositions, opt => opt.MapFrom(src => src.Positions));


            CreateMap<MPOrderDTO, tOrder>()
            .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId))
            .ForMember(dest => dest.kMarketplaceAccountId, opt => opt.MapFrom(src => src.kMarketplaceAccountId))
            .ForMember(dest => dest.sOrderNumber, opt => opt.MapFrom(src => src.OrderNumber))
            .ForMember(dest => dest.iOrderStatus, opt => opt.MapFrom(src => src.OrderStatus))
            .ForMember(dest => dest.sInternalHint, opt => opt.MapFrom(src => src.InternalHint))
            .ForMember(dest => dest.dCreationTime, opt => opt.MapFrom(src => src.CreationTime))
            .ForMember(dest => dest.dShippingTime, opt => opt.MapFrom(src => src.ShippingTime))
            .ForMember(dest => dest.sCustomerHint, opt => opt.MapFrom(src => src.CustomerHint))
            .ForMember(dest => dest.OrdersEdiMessage, opt => opt.MapFrom(src => src.EDIOrdersMessage))
            
            ;


            CreateMap<tOrderPosition, OrderPositionDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.kOrderPositionId))
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.kOrderId ?? 0))
                .ForMember(dest => dest.PositionType, opt => opt.MapFrom(src => src.iOrderPositionType ?? 0))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                .ForMember(dest => dest.VariantId, opt => opt.MapFrom(src => src.kVariantId ?? 0))
                .ForMember(dest => dest.NetPrice, opt => opt.MapFrom(src => src.dNetPrice ?? 0))
                .ForMember(dest => dest.Vat, opt => opt.MapFrom(src => src.dVat ?? 0))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.iQuantity ?? 0))
                .ForMember(dest => dest.FulfillableQuantity, opt => opt.MapFrom(src => src.iQuantity ?? 0))
                .ForMember(dest => dest.QuantityShipped, opt => opt.MapFrom(src => src.iQuantityShipped ?? 0))
                .ForMember(dest => dest.PositionHint, opt => opt.MapFrom(src => src.sPositionHint))
                .ForMember(dest => dest.LineItemNumber, opt => opt.MapFrom(src => src.LineItemNumber))
                .ForMember(dest => dest.EdiItemSection, opt => opt.MapFrom(src => src.EdiItemSection))
                .ForMember(dest => dest.VariantName, opt => opt.MapFrom(src => src.kVariant != null ? src.kVariant.Name : string.Empty));

            CreateMap<OrderPositionDTO, tOrderPosition>()
                .ForMember(dest => dest.kOrderPositionId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.kOrderId, opt => opt.MapFrom(src => src.OrderId))
                .ForMember(dest => dest.iOrderPositionType, opt => opt.MapFrom(src => src.PositionType))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.kVariantId, opt => opt.MapFrom(src => src.VariantId))
                .ForMember(dest => dest.dNetPrice, opt => opt.MapFrom(src => src.NetPrice))
                .ForMember(dest => dest.dVat, opt => opt.MapFrom(src => src.Vat))
                .ForMember(dest => dest.iQuantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.iQuantityShipped, opt => opt.MapFrom(src => src.QuantityShipped))
                .ForMember(dest => dest.sPositionHint, opt => opt.MapFrom(src => src.PositionHint));

            CreateMap<MPOrderPositionDTO, tOrderPosition>()
            .ForMember(dest => dest.iOrderPositionType, opt => opt.MapFrom(src => src.PositionType))
            .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.dNetPrice, opt => opt.MapFrom(src => src.PriceWithTax))
            .ForMember(dest => dest.dVat, opt => opt.MapFrom(src => src.Vat))
            .ForMember(dest => dest.iQuantity, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.iQuantityShipped, opt => opt.MapFrom(src => src.QuantityShipped))
            .ForMember(dest => dest.sPositionHint, opt => opt.MapFrom(src => src.PositionHint))
            .ForMember(dest => dest.LineItemNumber, opt => opt.MapFrom(src => src.LineItemNumber))
            .ForMember(dest => dest.EdiItemSection, opt => opt.MapFrom(src => src.EdiItemSection))
            ;

            CreateMap<tMarketplaceConfiguration, MarketplaceConfigurationDto>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MarketplaceConfigurationId));

            CreateMap<MarketplaceConfigurationDto, tMarketplaceConfiguration>()
                .ForMember(dest => dest.MarketplaceConfigurationId, opt => opt.MapFrom(src => src.Id));

            CreateMap<tMarketplaceCategory, MarketplaceCategoryDto>()
                .ForMember(dest => dest.MarketplaceCategoryId, opt => opt.MapFrom(src => src.kMarketplaceCategory))
                .ForMember(dest => dest.MarketplaceType, opt => opt.MapFrom(src => src.kMarketplaceType));

            CreateMap<MarketplaceCategoryDto, tMarketplaceCategory>()
                .ForMember(dest => dest.kMarketplaceCategory, opt => opt.MapFrom(src => src.MarketplaceCategoryId))
                .ForMember(dest => dest.kMarketplaceType, opt => opt.MapFrom(src => src.MarketplaceType));

            CreateMap<tManufacturer, ManufacturerDto>()
                .ForMember(dest => dest.ManufacturerId, opt => opt.MapFrom(src => src.kManufacturerId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.sAddress))
                .ForMember(dest => dest.ContactPerson, opt => opt.MapFrom(src => src.sContactPerson))
                .ReverseMap()
                .ForMember(dest => dest.kManufacturerId, opt => opt.MapFrom(src => src.ManufacturerId))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.sAddress, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.sContactPerson, opt => opt.MapFrom(src => src.ContactPerson));
            CreateMap<tLogEntry, LogEntryDTO>()
               .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.dTimestamp ?? DateTime.Now))
               .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.sMessage))
               .ForMember(dest => dest.LogLevelId, opt => opt.MapFrom(src => src.kLogLevelId ?? 0))
               .ForMember(dest => dest.LogTypeId, opt => opt.MapFrom(src => src.kLogTypeId ?? 0));

            // DTO to Entity
            CreateMap<LogEntryDTO, tLogEntry>()
                .ForMember(dest => dest.dTimestamp, opt => opt.MapFrom(src => src.Timestamp))
                .ForMember(dest => dest.sMessage, opt => opt.MapFrom(src => src.Message))
                .ForMember(dest => dest.kLogLevelId, opt => opt.MapFrom(src => src.LogLevelId))
                .ForMember(dest => dest.kLogTypeId, opt => opt.MapFrom(src => src.LogTypeId));

            CreateMap<tLanguage, LanguageDto>()
                  .ForMember(dest => dest.LanguageId, opt => opt.MapFrom(src => src.kLanguageId))
                  .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                  .ForMember(dest => dest.IsoCode, opt => opt.MapFrom(src => src.sIsoCode));

            CreateMap<LanguageDto, tLanguage>()
                .ForMember(dest => dest.kLanguageId, opt => opt.MapFrom(src => src.LanguageId))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.sIsoCode, opt => opt.MapFrom(src => src.IsoCode));
            CreateMap<tCustomerGroup, CustomerGroupDto>()
                 .ForMember(dest => dest.CustomerGroupId, opt => opt.MapFrom(src => src.kCustomerGroupId))
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName));
            CreateMap<CustomerGroupDto, tCustomerGroup>()
                .ForMember(dest => dest.kCustomerGroupId, opt => opt.MapFrom(src => src.CustomerGroupId))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name));
            CreateMap<tCustomerAddress, CustomerAddressDto>()
                .ForMember(dest => dest.CustomerAddressId, opt => opt.MapFrom(src => src.kCustomerAddressId))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.kCustomerId))
                .ForMember(dest => dest.AddressType, opt => opt.MapFrom(src => src.AddressType))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.sCompanyName))
                .ForMember(dest => dest.CompanyAddition, opt => opt.MapFrom(src => src.sCompanyAddition))
                .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.sSalutation))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.sTitle))
                .ForMember(dest => dest.Forename, opt => opt.MapFrom(src => src.sForename))
                .ForMember(dest => dest.Surname, opt => opt.MapFrom(src => src.sSurname))
                .ForMember(dest => dest.StreetAndHousenumber, opt => opt.MapFrom(src => src.sStreetAndHousenumber))
                .ForMember(dest => dest.AddressAddition, opt => opt.MapFrom(src => src.sAddressAddition))
                .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(src => src.sZipCode))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.sCity))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.sCountry))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.sState))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.sPhoneNumber))
                .ForMember(dest => dest.MobilePhoneNumber, opt => opt.MapFrom(src => src.sMobilePhoneNumber))
                .ForMember(dest => dest.FaxNumber, opt => opt.MapFrom(src => src.sFaxNumber))
                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.sEmailAddress))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.OdooId))
                .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.sWebsite));

            // Mapping from CustomerAddressDto to tCustomerAddress
            CreateMap<CustomerAddressDto, tCustomerAddress>()
                .ForMember(dest => dest.kCustomerAddressId, opt => opt.MapFrom(src => src.CustomerAddressId))
                .ForMember(dest => dest.kCustomerId, opt => opt.MapFrom(src => src.CustomerId))
                .ForMember(dest => dest.AddressType, opt => opt.MapFrom(src => src.AddressType))
                .ForMember(dest => dest.sCompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dest => dest.sCompanyAddition, opt => opt.MapFrom(src => src.CompanyAddition))
                .ForMember(dest => dest.sSalutation, opt => opt.MapFrom(src => src.Salutation))
                .ForMember(dest => dest.sTitle, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.sForename, opt => opt.MapFrom(src => src.Forename))
                .ForMember(dest => dest.sSurname, opt => opt.MapFrom(src => src.Surname))
                .ForMember(dest => dest.sStreetAndHousenumber, opt => opt.MapFrom(src => src.StreetAndHousenumber))
                .ForMember(dest => dest.sAddressAddition, opt => opt.MapFrom(src => src.AddressAddition))
                .ForMember(dest => dest.sZipCode, opt => opt.MapFrom(src => src.ZipCode))
                .ForMember(dest => dest.sCity, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.sCountry, opt => opt.MapFrom(src => src.Country))
                .ForMember(dest => dest.sState, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.sPhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.sMobilePhoneNumber, opt => opt.MapFrom(src => src.MobilePhoneNumber))
                .ForMember(dest => dest.sFaxNumber, opt => opt.MapFrom(src => src.FaxNumber))
                .ForMember(dest => dest.sEmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.OdooId , opt => opt.MapFrom(src => src.OdooId))
                .ForMember(dest => dest.sWebsite, opt => opt.MapFrom(src => src.Website));

            // Mapping from MPCustomerAddressDto to tCustomerAddress
            CreateMap<MPCustomerAddressDto, tCustomerAddress>()
                .ForMember(dest => dest.kCustomerAddressId, opt => opt.Ignore())
                .ForMember(dest => dest.kCustomerId, opt => opt.Ignore())
                .ForMember(dest => dest.AddressType, opt => opt.MapFrom(src => src.AddressType))
                .ForMember(dest => dest.sCompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dest => dest.sCompanyAddition, opt => opt.MapFrom(src => src.CompanyAddition))
                .ForMember(dest => dest.sSalutation, opt => opt.MapFrom(src => src.Salutation))
                .ForMember(dest => dest.sTitle, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.sForename, opt => opt.MapFrom(src => src.Forename))
                .ForMember(dest => dest.sSurname, opt => opt.MapFrom(src => src.Surname))
                .ForMember(dest => dest.sStreetAndHousenumber, opt => opt.MapFrom(src => src.StreetAndHousenumber))
                .ForMember(dest => dest.sAddressAddition, opt => opt.MapFrom(src => src.AddressAddition))
                .ForMember(dest => dest.sZipCode, opt => opt.MapFrom(src => src.ZipCode))
                .ForMember(dest => dest.sCity, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.sCountry, opt => opt.MapFrom(src => src.Country))
                .ForMember(dest => dest.sState, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.sPhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.sMobilePhoneNumber, opt => opt.MapFrom(src => src.MobilePhoneNumber))
                .ForMember(dest => dest.sFaxNumber, opt => opt.MapFrom(src => src.FaxNumber))
                .ForMember(dest => dest.sEmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.sWebsite, opt => opt.MapFrom(src => src.Website) );

            CreateMap<tCondition, ConditionDto>()
                .ForMember(dest => dest.ConditionId, opt => opt.MapFrom(src => src.kConditionId))
                .ForMember(dest => dest.ConditionName, opt => opt.MapFrom(src => src.sConditionName));

            // Mapping from ConditionDto to tCondition
            CreateMap<ConditionDto, tCondition>()
                .ForMember(dest => dest.kConditionId, opt => opt.MapFrom(src => src.ConditionId))
                .ForMember(dest => dest.sConditionName, opt => opt.MapFrom(src => src.ConditionName));

            CreateMap<tProductCategory, CategoryDto>()
                .ForMember(dest => dest.ProductCategoryId, opt => opt.MapFrom(src => src.kProductCategoryId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                .ForMember(dest => dest.UpperCategoryId, opt => opt.MapFrom(src => src.kUpperCategoryId))
                .ForMember(dest => dest.OdooId, opt => opt.MapFrom(src => src.kOdooReference))
                .ReverseMap()
                .ForMember(dest => dest.kProductCategoryId, opt => opt.MapFrom(src => src.ProductCategoryId))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.kUpperCategoryId, opt => opt.MapFrom(src => src.UpperCategoryId))
                .ForMember(dest => dest.kOdooReference, opt => opt.MapFrom(src => src.OdooId));

            CreateMap<MPCategoryDto,CategoryDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));

            CreateMap<tOdooAccount, OdooAccounts>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.DataBaseName, opt => opt.MapFrom(src => src.DataBaseName))
                .ForMember(dest => dest.marketplaceTypeId, opt => opt.MapFrom(src => src.kMarketplaceTypeId))
                .ForMember(dest => dest.URL, opt => opt.MapFrom(src => src.URL))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.kMarketplaceTypeId, opt => opt.MapFrom(src => src.marketplaceTypeId))
                .ForMember(dest => dest.DataBaseName, opt => opt.MapFrom(src => src.DataBaseName))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.URL, opt => opt.MapFrom(src => src.URL));


            CreateMap<tAttributeValue, AttributeValueDto>()
                .ForMember(dest => dest.AttributeValueId, opt => opt.MapFrom(src => src.kAttributeValueId))
                .ForMember(dest => dest.AttribueId, opt => opt.MapFrom(src => src.kAttribueId ?? 0))
                .ForMember(dest => dest.IntValue, opt => opt.MapFrom(src => src.iValue))
                .ForMember(dest => dest.StringValue, opt => opt.MapFrom(src => src.sValue))
                .ForMember(dest => dest.DoubleValue, opt => opt.MapFrom(src => src.dValue))
                .ForMember(dest => dest.BoolValue, opt => opt.MapFrom(src => src.bValue))
                .ForMember(dest => dest.ValueList, opt => opt.MapFrom(src => src.sValueList))
                .ReverseMap()
                .ForMember(dest => dest.kAttributeValueId, opt => opt.MapFrom(src => src.AttributeValueId))
                .ForMember(dest => dest.kAttribueId, opt => opt.MapFrom(src => src.AttribueId))
                .ForMember(dest => dest.iValue, opt => opt.MapFrom(src => src.IntValue))
                .ForMember(dest => dest.sValue, opt => opt.MapFrom(src => src.StringValue))
                .ForMember(dest => dest.dValue, opt => opt.MapFrom(src => src.DoubleValue))
                .ForMember(dest => dest.bValue, opt => opt.MapFrom(src => src.BoolValue))
                .ForMember(dest => dest.sValueList, opt => opt.MapFrom(src => src.ValueList));

            CreateMap<tAttribute, AttributeDto>()
                .ForMember(dest => dest.AttributeId, opt => opt.MapFrom(src => src.kAttributeId))
                .ForMember(dest => dest.AttributeGroupId, opt => opt.MapFrom(src => src.kAttributeGroupId ?? 0))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                .ReverseMap()
                .ForMember(dest => dest.kAttributeId, opt => opt.MapFrom(src => src.AttributeId))
                .ForMember(dest => dest.kAttributeGroupId, opt => opt.MapFrom(src => src.AttributeGroupId))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name));

            CreateMap<tAttributeGroup, AttributeGroupDto>()
                .ForMember(dest => dest.AttributeGroupId, opt => opt.MapFrom(src => src.kAttributeGroupId))
                .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.sGroupName))
                .ReverseMap()
                .ForMember(dest => dest.kAttributeGroupId, opt => opt.MapFrom(src => src.AttributeGroupId))
                .ForMember(dest => dest.sGroupName, opt => opt.MapFrom(src => src.GroupName));

            CreateMap<tAttributeEnabledMarketplace, AttributeEnabledMarketplaceDto>()
                .ForMember(dest => dest.AttributeEnabledMarketplacesId, opt => opt.MapFrom(src => src.kAttributeEnabledMarketplacesId))
                .ForMember(dest => dest.AttributId, opt => opt.MapFrom(src => src.kAttributId ?? 0))
                .ForMember(dest => dest.MarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId ?? 0))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.bEnabled ?? false))
                .ReverseMap()
                .ForMember(dest => dest.kAttributeEnabledMarketplacesId, opt => opt.MapFrom(src => src.AttributeEnabledMarketplacesId))
                .ForMember(dest => dest.kAttributId, opt => opt.MapFrom(src => src.AttributId))
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.MarketplaceId))
                .ForMember(dest => dest.bEnabled, opt => opt.MapFrom(src => src.Enabled));

            CreateMap<tShippingMethod, ShippingMethodDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.kShippingMethodId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.sName))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.dPrice ?? 0.00));

            // Mapping from ShippingMethodDTO to tShippingMethod
            CreateMap<ShippingMethodDTO, tShippingMethod>()
                .ForMember(dest => dest.kShippingMethodId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.dPrice, opt => opt.MapFrom(src => src.Price));

            CreateMap<tShopifyAccount, ShopifyAccountDTO>()
                .ForMember(dest => dest.MarketplaceTypeName, opt => opt.MapFrom(src => src.MarketplaceType.sName));
            CreateMap<ShopifyAccountDTO, tShopifyAccount>();
            CreateMap<tKauflandAccount, KauflandAccountDTO>()
                 .ForMember(dest => dest.MarketplaceTypeName, opt => opt.MapFrom(src => src.MarketPlaceType.sName));
            CreateMap<KauflandAccountDTO, tKauflandAccount>();

            CreateMap<MarketplaceTypeDTO, tMarketplaceType>()
                .ForMember(dest => dest.kMarketplaceType, opt => opt.MapFrom(src => src.kMarketplaceType))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.sName))
                //.ForMember(dest => dest.bEnabled, opt => opt.MapFrom(src => src.Enabled))
                .ReverseMap()
                .ForMember(dest => dest.kMarketplaceType, opt => opt.MapFrom(src => src.kMarketplaceType))
                .ForMember(dest => dest.sName, opt => opt.MapFrom(src => src.sName));
            //.ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.bEnabled));

            CreateMap<MPProductDTO, ProductDTO>();
            CreateMap<MPVariantDto, VariantDto>(); // if needed
            CreateMap<MPManufacturerDto, ManufacturerDto>();
            CreateMap<MPSalesChannelProductMappingDto, SalesChannelProductMappingDto>();
            CreateMap<MPConditionDto, ConditionDto>();
            CreateMap<MPResponsiblePersonGPSRDto, ResponsiblePersonGPSRDto>();

            CreateMap<MPCustomerDTO, CustomerDTO>();
            CreateMap<MPCustomerAddressDto, CustomerAddressDto>();
            CreateMap<MPOrderDTO, OrderDTO>()
                .ForMember(dest => dest.kMarketplaceId, opt => opt.MapFrom(src => src.kMarketplaceId ?? 0));
            CreateMap<MPOrderPositionDTO, OrderPositionDTO>();


            CreateMap<tOttoAccount, OttoAccountDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.AccessToken, opt => opt.MapFrom(src => src.AccessToken))
                .ForMember(dest => dest.AccountName, opt => opt.MapFrom(src => src.AccountName))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.ClientSecret, opt => opt.MapFrom(src => src.ClientSecret))
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.AccessToken, opt => opt.MapFrom(src => src.AccessToken))
                .ForMember(dest => dest.AccountName, opt => opt.MapFrom(src => src.AccountName))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.ClientSecret, opt => opt.MapFrom(src => src.ClientSecret));


        }
        private static double ParsePrice(string? price)
        {
            return double.TryParse(price, out var result) ? result : 0;
        }

        private static Dictionary<string, string> BuildAttributeDict(
                ShopifyVariant variant, IReadOnlyList<ShopifyOption>? defs)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 1; i <= 1000; i++)
            {
                // option value -------------------------------------------------
                if (variant.ExtensionData?.TryGetValue($"option{i}", out var optValEl) == true &&
                    optValEl.ValueKind == JsonValueKind.String)
                {
                    var optionValue = optValEl.GetString();

                    if (!string.IsNullOrWhiteSpace(optionValue))
                    {
                        // option name (key) -------------------------------------
                        string key = $"Option{i}";
                        if (defs != null)
                        {
                            ShopifyOption? def = defs.FirstOrDefault(o =>
                                o.Values != null &&
                                o.Values.Any(v => string.Equals(v, optionValue, StringComparison.OrdinalIgnoreCase)));

                            if (def != null && !string.IsNullOrWhiteSpace(def.Name))
                                key = def.Name!;
                        }

                        dict[key] = optionValue;
                    }
                }
            }


            return dict;
        }





        private static string GetTitleFromExtension(IDictionary<string, JsonElement>? ext)
        {
            if (ext != null && ext.TryGetValue("title", out var el) && el.ValueKind == JsonValueKind.String)
            {
                return el.GetString() ?? string.Empty;
            }
            return string.Empty;
        }

    }
}
