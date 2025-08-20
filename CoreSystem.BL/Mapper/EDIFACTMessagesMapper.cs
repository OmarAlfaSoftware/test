using CoreSystem.Shared.EDIMessages;
using CoreSystem.Shared.enums;
using CoreSystem.Shared.MarketplacesDtos;
using System.Globalization;
using System.Text.Json;

namespace CoreSystem.BL.Mapper
{
    public static class ORDERSMaping
    {
        public static List<MPOrderDTO> MapFromSftpServer(List<OrdersMessage> messages)
        {
            var orders = messages.Select(x => Map(x)).ToList();

            return orders;
        }


        private static MPOrderDTO Map(OrdersMessage message)
        {
            var ordeGroupsSection = message.SeedelFor.Contents.SelectMany(x => x.Groups).ToList();
            var orderMessage = ordeGroupsSection.SelectMany(x => x.Messages).FirstOrDefault();
            if (orderMessage is null)
            {
                return null;
            }

            //داه بيعبر عن مكان تسليم الشحنة للمشتري
            //داه برضو بيرجع ال GlN للمكان نفسه 
            var SublierAddress = orderMessage.Addresses.Where(x => x.Qualifier == CommonQualifiers.SUPPLIER).FirstOrDefault();
            var buyerAddress = orderMessage.Addresses.Where(x => x.Qualifier == CommonQualifiers.BUYER).FirstOrDefault();
            var dpAddress = orderMessage.Addresses.Where(x => x.Qualifier == CommonQualifiers.DELIVERY_PARTY).FirstOrDefault() ?? buyerAddress;
            var orderPostionMessages = orderMessage.Items;
            var dateString = orderMessage.Date.Where(x => x.Qualifier == "137").Select(x => x.Date).FirstOrDefault();
            DateTime creationTime;

            DateTime.TryParseExact(dateString, "yyyyMMdd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out creationTime);




            var order = new MPOrderDTO
            {
                EDIOrdersMessage = JsonSerializer.Serialize(message),
                OrderNumber = orderMessage?.References.FirstOrDefault(x => x.Qualifier == CommonQualifiers.ORDER_NUMBER).Reference ?? "",
                Address = new MPCustomerAddressDto
                {
                    Identifier = dpAddress?.Identifier ?? "",
                    CompanyName = dpAddress?.PartyName1 ?? "",
                    StreetAndHousenumber = dpAddress?.Street1 ?? "",
                    City = dpAddress?.City ?? "",
                    Country = dpAddress?.Country ?? "",
                    ZipCode = dpAddress?.PostalCode ?? "",
                },

                Positions = buildOrderItems(orderPostionMessages),
                OrderStatus = (int)MediaMarktOrderMessageStatus.OrderSavedFromSFTP,
                InternalHint = "",
                kMarketplaceId = (int)MarketplaceType.MediaMarkt,
                CreationTime = creationTime,
                Customer = new MPCustomerDTO
                {
                    kMarketplaceId = (int)MarketplaceType.MediaMarkt,
                    CustomerNumber = message.SeedelFor.Contents.FirstOrDefault()?.InterchangeControl?.Receiver ?? "",
                    Name = "Media Markt",
                    Address = new MPCustomerAddressDto
                    {
                        Identifier = buyerAddress?.Identifier ?? "",
                        CompanyName = "Media Markt",
                        StreetAndHousenumber = buyerAddress?.Street1 ?? "",
                        City = buyerAddress?.City ?? "",
                        Country = buyerAddress?.Country ?? "",
                        ZipCode = buyerAddress?.PostalCode ?? "",
                    }
                },

            };

            return order;
        }

        private static List<MPOrderPositionDTO> buildOrderItems(List<OrdersItemInfo> ordersItems)
        {

            var result = ordersItems.Select(orderItem =>
            {
                //per unit no taxes
                var messageUnitNetPrice = orderItem.AmountDetails.FirstOrDefault(x => x.Qualifier == OrdersQualifiers.UNIT_PRICE);
                var messageUnitGrossPrice = orderItem.AmountDetails.FirstOrDefault(x => x.Qualifier == OrdersQualifiers.GROSS_PRICE);

                var mappedUnitPrice = double.Parse((messageUnitNetPrice ?? messageUnitGrossPrice)?.Amount);
                var item = new MPOrderPositionDTO
                {
                    Name = string.Join(",", orderItem.ItemPosition.ItemDescription),
                    Quantity = int.Parse(orderItem.Quantity.FirstOrDefault(x => x.Qualifier == OrdersQualifiers.ORDERED_QUANTITY)?.Quantity),
                    PriceWithTax = mappedUnitPrice,
                    QuantityShipped = 0,
                    FulfillableQuantity = orderItem.Quantity.Select(x => int.Parse(x.Quantity)).FirstOrDefault(),
                    PositionHint = "",
                    MPVariantDto = new MPVariantDto
                    {
                        Name = string.Join(",", orderItem.ItemPosition.ItemDescription),
                        Quantity = orderItem.Quantity.Select(x => int.Parse(x.Quantity)).FirstOrDefault(),
                        NetPrice = orderItem.AmountDetails.Where(x => x.Qualifier == "203").Select(x => decimal.Parse(x.Amount)).FirstOrDefault(),
                        Sku = orderItem.ItemNumbers.Where(x => x.Qualifier == CommonQualifiers.SUPPLIER_ITEM_NUMBER).Select(x => x.ItemNumberValue).FirstOrDefault(),
                        Barcode = orderItem.ItemNumbers.Where(x => x.Qualifier == CommonQualifiers.SUPPLIER_VERSION_NUMBER).Select(x => x.ItemNumberValue).FirstOrDefault(),
                    },
                    EdiItemSection = JsonSerializer.Serialize(orderItem),
                    LineItemNumber = orderItem.ItemPosition.LineItemNumber,
                    PositionType = 0,
                    Vat = 0,
                };

                return item;
            }).ToList();

            return result;
        }
    }
    public static class ORDRSPMaping
    {
        public static List<OrderResponseMessage> MapToOrderResponses(List<MPOrderDTO> orders)
        {
            var result = new List<OrderResponseMessage>();
            if (orders == null || orders.Count == 0)
            {
                return result;
            }

            foreach (var order in orders)
            {
                var orderResponseMessage = Map(order);
                result.Add(orderResponseMessage);
            }
            //var ordersMessages = orders.Select(dtoItem => Map(dtoItem)).ToList();
            return result;
        }

        private static OrderResponseMessage Map(MPOrderDTO order)
        {
            var ordersMessage = JsonSerializer.Deserialize<OrdersMessage>(order.EDIOrdersMessage);
            var OriginalMessage = ordersMessage?.SeedelFor?.Contents?.FirstOrDefault()?.Groups?.FirstOrDefault()?.Messages?.FirstOrDefault();

            var orderResponseMessage = new OrderResponseMessage
            {
                SeedelFor = new SeedelForRoot
                {
                    SeeAg = new SeeAgHeader
                    {
                        Copyright = "aurebus",
                        CreationDate = DateTime.UtcNow.ToString("yyyy-mm-dd"),
                        Message = "SEEDELFOR_V3_0"
                    },
                    Contents = new List<OrdersContentSection>
                    {
                        new OrdersContentSection
                        {
                            InterchangeControl=new InterchangeControl
                            {
                                Sender = TradingPartnerConfig.GLN,
                                Receiver=MediaMarktConfig.GLN,
                                ApplicationReference="ORDERS"
                            },
                            Groups=new List<OrdersGroupSection>
                            {
                                new OrdersGroupSection
                                {
                                    Messages=new List<OrdersMessageSection>
                                    {
                                        new OrdersMessageSection
                                        {

                                            Addresses= OriginalMessage?.Addresses,
                                            Items=MapeItems(order),
                                            References = new List<ReferenceInfo>
                                            {
                                                new ReferenceInfo
                                                {
                                                    Qualifier = CommonQualifiers.ORDER_NUMBER,
                                                    Reference = order.OrderNumber,
                                                    ReferenceDate = order.CreationTime.ToString("yyyyMMdd")
                                                },
                                                new ReferenceInfo
                                                {
                                                    Qualifier = CommonQualifiers.PURCHASE_ORDER_REFERENCE,
                                                    Reference = order.OrderNumber
                                                }
                                            },
                                            Currency = new List<CurrencyInfo>
                                            {
                                                new CurrencyInfo
                                                {
                                                    Qualifier = CommonQualifiers.REFERNCE_CURRENCY,
                                                    Currency = order.Invoices.FirstOrDefault()?.Currency 
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            return orderResponseMessage;
        }

        private static List<OrdersItemInfo> MapeItems(MPOrderDTO order)
        {
            var ordersMessage = JsonSerializer.Deserialize<OrdersMessage>(order.EDIOrdersMessage);
            var OriginalMessageItems = ordersMessage?.SeedelFor?.Contents?.FirstOrDefault()?.Groups?.FirstOrDefault()?.Messages?.FirstOrDefault().Items;

            var isCanceld = order.OdooOrderStatus == OdooOrderStatus.cancel;
            var qantity = new QuantityInfo
            {
                Qualifier = OrdersQualifiers.Out_of_Inventory_quantity,
                Quantity = isCanceld ? "0" : order.Positions.Sum(x => x.Quantity).ToString(),
                QuantityUnit = "PCE" // Assuming PCE is the unit of measure
            };

            var result = OriginalMessageItems.Select(x =>
            {
                if (isCanceld)
                {
                    x.Quantity.ForEach(x => x.Qualifier = OrdersQualifiers.Out_of_Inventory_quantity);
                }

                var item = new OrdersItemInfo
                {
                    ItemPosition = x.ItemPosition,
                    ItemNumbers = x.ItemNumbers,
                    Quantity = x.Quantity,
                    AmountDetails = x.AmountDetails,
                    References = new List<ReferenceInfo>
                {
                    new ReferenceInfo
                    {
                        Qualifier = "ON",
                        Reference = order.OrderNumber,
                        ReferenceDate = order.CreationTime.ToString("yyyyMMdd")
                    },
                    new ReferenceInfo
                    {
                        Qualifier = "POR",
                        Reference = order.OrderNumber,
                    }
                }
                };

                return item;
            }).ToList();

            return result;
        }
    }


    public static class DESADVMaping
    {
        public static List<EdifactDesadvMessage> MapFromOrder(List<MPOrderDTO> orders)
        {
            var result = orders.Select(x => Map(x)).ToList();
            return result;
        }


        private static EdifactDesadvMessage Map(MPOrderDTO order)
        {
            var message = new EdifactDesadvMessage
            {
                SeeDesadv = new SeeDesadvRoot
                {
                    SeeAg = BuildSeeDesAdvHeader(),
                    Contents = BuildDesadvContentSection(order)
                },
            };

            return message;
        }

        public static SeeAgHeader BuildSeeDesAdvHeader()
        {
            var header = new SeeAgHeader
            {
                Copyright = "orderItem",
                CreationDate = DateTime.UtcNow.ToString("yyyy-mm-dd"),
                Message = "SEEDESADV_V3_0"
            };

            return header;
        }

        private static List<DesadvContentSection> BuildDesadvContentSection(MPOrderDTO order)
        {
            var ordersMessage = JsonSerializer.Deserialize<OrdersMessage>(order.EDIOrdersMessage);
            var OriginalMessage = ordersMessage?.SeedelFor?.Contents?.FirstOrDefault()?.Groups?.FirstOrDefault()?.Messages?.FirstOrDefault();

            var shipping = order.Shipments.FirstOrDefault(s => s.Status == ShipmentStatus.Done);
            OriginalMessage.Addresses.Add(new AddressInfo
            {
                Qualifier = CommonQualifiers.CARRIER,
                Identifier = shipping?.Carrier.GLN ?? "",
                PartyName1 = shipping?.Carrier?.Name ?? ""                
            });

            var desadvContentSection = new DesadvContentSection
            {
                InterchangeControl = new InterchangeControl
                {
                    Sender = TradingPartnerConfig.GLN,
                    Receiver = MediaMarktConfig.GLN,
                },
                Groups = new List<DesadvGroupSection>
                {
                    new DesadvGroupSection
                    {
                        Messages=new List<DesadvMessageSection>
                        {
                            new DesadvMessageSection
                            {
                                MessageEnvelope=new MessageEnvelope
                                {

                                },
                                Addresses = OriginalMessage.Addresses,
                                AdvancedShippingNotice=new List<AdvancedShippingNotice>
                                {
                                    new AdvancedShippingNotice
                                    {
                                        References=new List<ReferenceInfo>
                                        {
                                            new ReferenceInfo
                                            {
                                                Qualifier="ON",
                                                Reference=order.OrderNumber,
                                                ReferenceDate=order.CreationTime.ToString("yyyyMMdd")
                                            }
                                        },
                                        Dates=new List<DateInfo>
                                        {
                                            new DateInfo
                                            {
                                                Qualifier="2",
                                                Date= shipping?.ScheduledDate.ToString("yyyyMMdd")
                                            }
                                        },
                                        Items=buildDesadvItemInfo(order)
                                    }
                                },
                                TransportDetails = new DesadvTransportDetails
                                {
                                    TransportMode = shipping?.ModeOfTransport ?? "30", // Assuming 30 is the default transport mode
                                    TrackingNumber = shipping?.TrackingReference ?? "",                                    
                                },
                            },

                        },
                    }
                }
            };

            return new List<DesadvContentSection>
            {
                desadvContentSection
            };
        }

        private static List<DesadvItemInfo> buildDesadvItemInfo(MPOrderDTO order)
        {
            var ordersMessage = JsonSerializer.Deserialize<OrdersMessage>(order.EDIOrdersMessage);
            var OriginalMessage = ordersMessage?.SeedelFor?.Contents?.FirstOrDefault()?.Groups?.FirstOrDefault()?.Messages?.FirstOrDefault();

            var restul = order.Positions.Select(x =>
            {
                var originalItem = JsonSerializer.Deserialize<OrdersItemInfo>(x.EdiItemSection);
                var item = new DesadvItemInfo
                {
                    ItemPosition = originalItem.ItemPosition,
                    ItemNumbers = originalItem.ItemNumbers,

                    Quantity = new List<QuantityInfo>
                    {
                        new QuantityInfo
                        {
                            Qualifier="12",
                            Quantity=x.Quantity.ToString(),
                            QuantityUnit="PCE"//هنا عايز الوحدة بتاع الكمية يعني مثلا قطعة ولا packs 
                        }
                    },

                    WeightAndVolume = new WeightAndVolumeInfo
                    {
                        NetWeight = x.MPVariantDto?.Weight.ToString() ?? "",
                        GrossWeight = x.MPVariantDto?.Weight.ToString() ?? "",
                        UnitOfWeight = "",//وداه بيعبر عن الوحد للوزن
                        Length = x.MPVariantDto?.Length.ToString() ?? "",
                        Width = x.MPVariantDto?.Width.ToString() ?? "",
                        Height = "",//محتاجين ال hight وداه مش موجود في ال dto
                        MeasurementUnit = ""//نفس الكلام هنا وحدة القياس نفسها 
                    },


                };

                return item;
            });
            return new List<DesadvItemInfo>();
        }


    }
    public static class INVOICEMapping
    {
        public static List<EdifactInvoicMessage> MapFromOrder(List<MPOrderDTO> orders)
        {
            var result = orders.Select(x => Map(x)).ToList();
            return result;
        }

        public static EdifactInvoicMessage Map(MPOrderDTO order)
        {
            var ordersMessage = JsonSerializer.Deserialize<OrdersMessage>(order.EDIOrdersMessage);
            var OriginalMessage = ordersMessage?.SeedelFor?.Contents?.FirstOrDefault()?.Groups?.FirstOrDefault()?.Messages?.FirstOrDefault();
            var invoice = order.Invoices.FirstOrDefault(i => i.Status == InvoiceStatus.Posted);
            var generalVatPercentage = order.Positions.Select(p => p.MPTax?.Rate.ToString()).FirstOrDefault(); // Assuming all items have the same VAT percentage, otherwise you need to handle it differently
            var totalLineItemsAmount = order.Invoices.FirstOrDefault()?.TotalAmountWithTax.ToString("F2") ?? "0.00";
            var mappedItems = order.Positions.Select(dtoItem =>
            {
                var originalItem = JsonSerializer.Deserialize<OrdersItemInfo>(dtoItem.EdiItemSection);
                var item = new InvoicItemInfo
                {
                    ItemPosition = originalItem.ItemPosition,
                    ItemNumbers = originalItem.ItemNumbers.Select(n => new InvoicItemNumber
                    {
                        Qualifier = n.Qualifier,
                        ItemNumberValue = n.ItemNumberValue
                    }).ToList(),

                    Quantity = originalItem.Quantity,
                    References = originalItem.References,
                    Tax = new List<TaxDetail>
                    {
                        new TaxDetail
                        {
                            Qualifier = "VAT",
                            TaxPecentage = dtoItem.MPTax.Rate.ToString(),
                            AdditionalInfo = order.Customer.VatNumber ?? ""
                        }
                    },
                    Prices = new List<PriceInfo>
                    {
                        new PriceInfo
                        {
                            Qualifier = OrdersQualifiers.UNIT_PRICE,
                            Price = dtoItem.UnitPrice.ToString("F2")
                        }
                    },
                };
                return item;
            }).ToList();


            var message = new EdifactInvoicMessage
            {
                SeeInvoic = new SeeInvoicRoot
                {
                    SeeAg = new SeeAgHeader
                    {
                        Copyright = "aurebus",
                        CreationDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                        Message = "SEEINVOIC_V3_0"
                    },
                    Contents = new List<InvoicContentSection>
                    {
                        new InvoicContentSection
                        {
                            InterchangeControl = new InterchangeControl
                            {
                                Sender = TradingPartnerConfig.GLN,
                                Receiver=MediaMarktConfig.GLN,
                                ApplicationReference = "INVOIC"
                            },
                            Groups = new List<InvoicGroupSection>
                            {
                                new InvoicGroupSection
                                {
                                    Messages = new List<InvoicMessageSection>
                                    {
                                        new InvoicMessageSection
                                        {
                                            MessageEnvelope = new MessageEnvelope(),
                                            Addresses = OriginalMessage.Addresses,
                                            Reference = new List<ReferenceInfo>
                                            {
                                                //order number
                                                new ReferenceInfo
                                                {
                                                    Qualifier = CommonQualifiers.ORDER_NUMBER,
                                                    Reference = order.OrderNumber,
                                                    ReferenceDate = order.CreationTime.ToString("yyyyMMdd")
                                                },
                                                new ReferenceInfo
                                                {
                                                    Qualifier = CommonQualifiers.INVOICE_PARTY,
                                                    Reference = order.Invoices.FirstOrDefault()?.InvoiceNumber,
                                                    ReferenceDate = order.Invoices.FirstOrDefault()?.InvoiceDate.ToString("yyyyMMdd")
                                                }
                                            },
                                            Dates = new List<DateInfo>
                                            {
                                                new DateInfo
                                                {
                                                    Qualifier = CommonQualifiers.DOCUMENT_DATE, // Invoice creation date
                                                    Date = invoice?.InvoiceDate.ToString("yyyyMMdd")
                                                },
                                                new DateInfo
                                                {
                                                    Qualifier = CommonQualifiers.PAYMENT_DUE_DATE, // Invoice due date
                                                    Date = invoice?.DueDate.ToString("yyyyMMdd")
                                                }
                                            },
                                            Currencies = new List<CurrencyInfo>
                                            {
                                                new CurrencyInfo
                                                {
                                                    Qualifier = CommonQualifiers.REFERNCE_CURRENCY,
                                                    Currency = invoice?.Currency 
                                                }
                                            },
                                            Tax = new List<TaxDetail>
                                            {
                                                new TaxDetail
                                                {
                                                    Qualifier = "VAT",
                                                    TaxPecentage = generalVatPercentage,
                                                    AdditionalInfo = order.Customer.VatNumber ?? "",
                                                }
                                            },
                                            Amounts = new List<AmountDetail>
                                            {
                                                new AmountDetail
                                                {
                                                    Qualifier = OrdersQualifiers.TOTAL_LINE_ITEMS_AMOUNT_INCLUDE_TAX,//With taxes
                                                    Amount = invoice?.TotalAmountWithTax.ToString("F2"),
                                                    Currency = invoice?.Currency 
                                                },
                                                new AmountDetail
                                                {
                                                    Qualifier = OrdersQualifiers.TAX_AMOUNT,
                                                    Amount = $"{invoice.TaxAmount}",
                                                    Currency = invoice?.Currency
                                                },
                                                new AmountDetail
                                                {
                                                    Qualifier = OrdersQualifiers.TAXABLE_AMOUNT,//Without taxes
                                                    Amount = invoice?.TotalAmountWithoutTax.ToString("F2"),
                                                    Currency = invoice?.Currency 
                                                },
                                            },
                                            Items = mappedItems,


                                        }
                                    },
                                    Summary = new InvoicSummarySection
                                    {
                                        Amounts = new List<AmountDetail>
                                        {
                                            new AmountDetail
                                            {
                                                Qualifier = OrdersQualifiers.TOTAL_LINE_ITEMS_AMOUNT_INCLUDE_TAX,
                                                Amount = order.Invoices.FirstOrDefault()?.TotalAmountWithTax.ToString("F2"),
                                                Currency = order.Invoices.FirstOrDefault()?.Currency 
                                            }
                                        },
                                        Tax = new List<InvoicTax>
                                        {
                                            new InvoicTax
                                            {
                                                Qualifier = "VAT",
                                                TaxPercentage = generalVatPercentage, 
                                                Amounts = new List<AmountDetail>
                                                {
                                                    new AmountDetail
                                                    {
                                                        Qualifier = OrdersQualifiers.TAX_AMOUNT,
                                                        Amount = invoice?.TaxAmount.ToString("F2"),
                                                        Currency = invoice?.Currency 
                                                    },
                                                    new AmountDetail
                                                    {
                                                        Qualifier = OrdersQualifiers.TAXABLE_AMOUNT,
                                                        Amount = invoice?.TotalAmountWithoutTax.ToString("F2"),
                                                        Currency = invoice?.Currency 
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };
            return message;
        }

    }
}