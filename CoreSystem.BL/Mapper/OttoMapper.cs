using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.MarketplacesDtos;


public static class OttoMapper
{
    public static List<MPProductDTO> MapToProductDto(List<OttoProductVariation> ottoProdVars)
    {
        if (ottoProdVars is not { Count: > 0 }) return new List<MPProductDTO>();
        var productsVariationsDictoinary = ottoProdVars.GroupBy(p => p.ProductReference)
            .ToDictionary(g => g.Key, g => g.ToList()); ;


        var productDtos = new List<MPProductDTO>();
        foreach (var productVariationGroup in productsVariationsDictoinary)
        {
            var productReference = productVariationGroup.Key;
            var variations = productVariationGroup.Value;
            if (variations == null || variations.Count == 0) continue;

            var productDto = new MPProductDTO
            {
                Sku = productReference, //not usable
                Name = productReference,
                Description = variations.First().ProductDescription?.Description,
                Enabled = true,
                Category = new MPCategoryDto
                {
                    Name = variations.First().ProductDescription?.Category,
                },
                Variants = MapToVariantsDtoList(variations),
            };
            productDtos.Add(productDto);
        }


        return productDtos;
    }
    public static List<MPVariantDto> MapToVariantsDtoList(List<OttoProductVariation> ottoProdVars)
    {
        if (ottoProdVars == null || ottoProdVars.Count == 0) return new List<MPVariantDto>();

        var variantsDto = new List<MPVariantDto>();
        foreach (var ottoProdVar in ottoProdVars)
        {
            var variantDto = MapToVariantDto(ottoProdVar);
            if (variantDto != null)
            {
                variantsDto.Add(variantDto);
            }
        }

        return variantsDto;
    }
    public static MPVariantDto MapToVariantDto(OttoProductVariation ottoProdVar)
    {
        if (ottoProdVar == null) return null;


        return new MPVariantDto
        {
            Sku = ottoProdVar.Sku,
            Barcode = ottoProdVar.Ean,
            NetPrice = ottoProdVar.Pricing?.StandardPrice?.Amount ?? 0,
            Quantity = 0, // Otto doesn't provide quantity in productVariationGroup variations
            Name = ottoProdVar.ProductDescription.Category,

            Attributes = MapProductAttributes(ottoProdVar.ProductDescription?.Attributes)
        };
    }
    public static ProductVariationQuantityDto MapToOttoProductVariantDto(MPProductStockDTO variantDto)
    {
        if (variantDto == null) return null;
        return new ProductVariationQuantityDto
        {
            Sku = variantDto.Sku,
            Quantity = variantDto.StockAvailable,
        };
    }
    public static List<ProductVariationQuantityDto> MapToOttoProductVariantDtoList(List<MPProductStockDTO> variantDtos)
    {
        if (variantDtos == null || variantDtos.Count == 0) return new List<ProductVariationQuantityDto>();
        var productVariationQuantities = new List<ProductVariationQuantityDto>();
        foreach (var variantDto in variantDtos)
        {
            var productVariationQuantity = MapToOttoProductVariantDto(variantDto);
            if (productVariationQuantity != null)
            {
                productVariationQuantities.Add(productVariationQuantity);
            }
        }
        return productVariationQuantities;
    }
    private static Dictionary<string, string> MapProductAttributes(List<ProductAttribute>? attributes)
    {
        var attributesDictionary = new Dictionary<string, string>();
        if (attributes != null)
        {
            foreach (var attribute in attributes)
            {
                attributesDictionary[attribute.Name] = string.Join(", ", attribute.Values);
            }
        }
        return attributesDictionary;
    }



    public static List<MPOrderDTO> MapToOrderDtoList(List<OttoOrderResource> ottoOrders)
    {
        #region for debugging purposes
        var ordersMissingBothAddress = ottoOrders.Where(o => o.DeliveryAddress == null && o.InvoiceAddress == null).ToList();
        var ordersMissingOneAddress = ottoOrders.Where(o => o.DeliveryAddress == null || o.InvoiceAddress == null).ToList();
        #endregion


        if (ottoOrders == null || ottoOrders.Count == 0) return new List<MPOrderDTO>();
        var orderDtos = new List<MPOrderDTO>();
        foreach (var ottoOrder in ottoOrders)
        {
            var orderDto = MapToOrderDto(ottoOrder);
            if (orderDto != null)
            {
                orderDtos.Add(orderDto);
            }
        }
        return orderDtos;
    }

    public static MPOrderDTO MapToOrderDto(OttoOrderResource ottoOrder)
    {
        if (ottoOrder == null) return null;

        return new MPOrderDTO
        {
            OrderNumber = ottoOrder.OrderNumber,
            CreationTime = ottoOrder.OrderDate,
            Customer = MapCustomerDto(ottoOrder),
            Positions = MapToOrderPositionsDto(ottoOrder.PositionItems),
            Address = new MPCustomerAddressDto
            {
                Forename = ottoOrder.DeliveryAddress?.FirstName,
                Surname = ottoOrder.DeliveryAddress?.LastName,
                Salutation = ottoOrder.DeliveryAddress?.Salutation,
                PhoneNumber = ottoOrder.DeliveryAddress?.PhoneNumber,
                AddressAddition = ottoOrder.DeliveryAddress?.HouseNumber,
                StreetAndHousenumber = $"{ottoOrder.DeliveryAddress?.Street} - {ottoOrder.DeliveryAddress?.HouseNumber}",
                ZipCode = ottoOrder.DeliveryAddress?.ZipCode,
                City = ottoOrder.DeliveryAddress?.City,
                Country = ottoOrder.DeliveryAddress?.CountryCode,
            },
        };
    }

    private static List<MPOrderPositionDTO> MapToOrderPositionsDto(List<OttoPositionItem> positionItems)
    {
        var items = new List<MPOrderPositionDTO>();
        if (positionItems == null || positionItems.Count == 0) return items;
        foreach (var item in positionItems)
        {
            var orderPositionDto = new MPOrderPositionDTO
            {
                Name = item.Product?.ProductTitle,
                PriceWithTax = (double)item.ItemValueGrossPrice.Amount,
                Vat = (double)item.Product?.VatRate,
            };
            items.Add(orderPositionDto);
        }

        return items;
    }

    public static MPCustomerDTO MapCustomerDto(OttoOrderResource ottoOrder)
    {
        var address = ottoOrder.InvoiceAddress ?? ottoOrder.DeliveryAddress;
        var customerAddressDto = new MPCustomerAddressDto
        {
            Forename = address?.FirstName,
            Surname = address?.LastName,
            Salutation = address?.Salutation,
            PhoneNumber = address?.PhoneNumber,
            AddressAddition = address?.HouseNumber,
            StreetAndHousenumber = $"{address?.Street} - {address?.HouseNumber}",
            ZipCode = address?.ZipCode,
            City = address?.City,
            Country = address?.CountryCode,
        };

        return new MPCustomerDTO
        {
            CustomerNumber = $"{address.FirstName}_{address.LastName}",
            Address = customerAddressDto,
        };
    }
}