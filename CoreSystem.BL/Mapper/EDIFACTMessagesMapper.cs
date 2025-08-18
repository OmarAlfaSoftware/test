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
            var dpAddress = orderMessage.Addresses.Where(x => x.Qualifier == CommonQualifiers.DELIVERY_PARTY).FirstOrDefault();
            var SublierAddress = orderMessage.Addresses.Where(x => x.Qualifier == CommonQualifiers.SUPPLIER).FirstOrDefault();
            var buyerAddress = orderMessage.Addresses.Where(x => x.Qualifier == CommonQualifiers.BUYER).FirstOrDefault();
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


            var result = ordersItems.Select(x => new MPOrderPositionDTO
            {
                Name = string.Join(",", x.ItemPosition.ItemDescription),
                Quantity = int.Parse(x.Quantity.FirstOrDefault(x => x.Qualifier == OrdersQualifiers.ORDERED_QUANTITY)?.Quantity),
                NetPrice = x.AmountDetails.Where(x => x.Qualifier == "203").Select(x => double.Parse(x.Amount)).FirstOrDefault(),
                QuantityShipped = 0,
                FulfillableQuantity = x.Quantity.Select(x => int.Parse(x.Quantity)).FirstOrDefault(),
                PositionHint = "",
                MPVariantDto = new MPVariantDto
                {
                    Name = string.Join(",", x.ItemPosition.ItemDescription),
                    Quantity = x.Quantity.Select(x => int.Parse(x.Quantity)).FirstOrDefault(),
                    NetPrice = x.AmountDetails.Where(x => x.Qualifier == "203").Select(x => decimal.Parse(x.Amount)).FirstOrDefault(),
                    Sku = x.ItemNumbers.Where(x => x.Qualifier == CommonQualifiers.SUPPLIER_ITEM_NUMBER).Select(x => x.ItemNumberValue).FirstOrDefault(),
                },
                //???
                PositionType = 0,
                Vat = 0,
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
            var ordersMessages = orders.Select(x => Map(x)).ToList();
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
                                                    Currency = order.Invoices.FirstOrDefault()?.Currency ?? "EUR"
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

            var result = OriginalMessageItems.Select(x => new OrdersItemInfo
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
                },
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
                Copyright = "x",
                CreationDate = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                Message = "SEEDESADV_V3_0"
            };

            return header;
        }

        private static List<DesadvContentSection> BuildDesadvContentSection(MPOrderDTO order)
        {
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
                                Addresses=new List<AddressInfo>
                                {
                                    new AddressInfo
                                    {
                                        Qualifier="SU",
                                        Identifier="",//Need Supplier Data in MpOrderDto
                                        Name1=""//Need Supplier Data in MpOrderDto,
                                    },
                                    new AddressInfo
                                    {
                                        Qualifier="BY",
                                        Identifier="",//Need MMS Data in MpOrderDto =>Global Location Number
                                        Name1=""//Need MMS Data in MpOrderDto =>MMS Name
                                    },
                                    //This Section is For Invoice Data and Should Have The Same Byer Info (BY Qualifier)
                                     new AddressInfo
                                     {
                                        Qualifier="IV",
                                        Identifier="",//Need MMS Data in MpOrderDto =>Global Location Number
                                        Name1=""//Need MMS Data in MpOrderDto =>MMS Name
                                     },
                                     //مكان تسليم الشحنة 
                                      new AddressInfo
                                      {
                                        Qualifier="DP",
                                        Identifier="",//Need Shipping Adres GLN()=> Global Location Number
                                        Name1=order.Address?.CompanyName??"",
                                        City=order.Address?.City??"",
                                        Country=order.Address?.Country??"",
                                        Street1=order.Address?.StreetAndHousenumber??"",
                                        PostalCode=order.Address?.ZipCode??"",
                                      },
                                      //المستلم النهائي للشحنة
                                      new AddressInfo
                                      {
                                        Qualifier="UC",
                                        Identifier="",//Need Customer Adres GLN()=> Global Location Number(Media Market)
                                        Name1=order.Customer?.Address.CompanyName??"",
                                        City=order.Customer?.Address?.City??"",
                                        Country=order.Customer?.Address?.Country??"",
                                        Street1=order.Customer?.Address?.StreetAndHousenumber??"",
                                        PostalCode=order.Customer?.Address?.ZipCode??"",
                                      }
                                },
                                AdvancedShippingNotice=new List<AdvancedShippingNotice>
                                {

                                    new AdvancedShippingNotice
                                    {
                                        //الجزء داه مسئول عن رقم الطلب والتاريخ بتاعه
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
                                                Date=""//وداه بيعبر عن التاريخ المتوقع لتوصيل الشحنة نفسها للمشتري
                                            },
                                            new DateInfo
                                            {
                                                Qualifier="137",
                                                Date=""//وداه بيعبر عن تاريخ انشاء المستند او الرسالة نفسها بتاعة ال edi
                                            }
                                        },

                                        //وداه طبعا مسئول عن جز ال items 
                                        Items=buildDesadvItemInfo(order)
                                    }
                                },
                                MessageEnvelope=new MessageEnvelope
                                {

                                }
                            },

                        },
                    }
                }
            };

            return new List<DesadvContentSection>();
        }

        private static List<DesadvItemInfo> buildDesadvItemInfo(MPOrderDTO order)
        {
            var restul = order.Positions.Select(x => new DesadvItemInfo
            {
                ItemPosition = new ItemPosition
                {
                    LineItemNumber = "",//داه بيعبر عن رقم بند الصنف في الفاتورة نفسها و
                    ItemDescription = new List<string> { x.Name }
                },
                //داه بيعبر عن الكمية المفروض اني اسلمها للعميل بس في حاجات تاني زي الكمية الي استلمها العميل مثلا بكود59  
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

                ItemNumbers = new List<ItemNumber>
                {
                    //رقم المنيج عن المورد نفسه وهنفضترض دلوقتي انهم ال sku بتاع المنتيج بس محتاجين نتاكد منها 
                    new ItemNumber
                    {
                        Qualifier="SA",
                        ItemNumberValue=x.MPVariantDto?.Sku??""
                    },
                    //داه الرقم التعريفي للمنتج عند المشتري نفسه وهنفتضرض انهم واحد برضو 
                     new ItemNumber
                     {
                        Qualifier="IN",
                        ItemNumberValue=x.MPVariantDto?.Sku??""
                     },
                     //,وداه بيعبر عن الباركود بتاع المنتج نفسه عالميا يعني والحمد لله داه موجود
                     new ItemNumber
                     {
                        Qualifier="EN",
                        ItemNumberValue=x.MPVariantDto?.Barcode??""
                     },

                }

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
                                            Tax = new List<TaxDetail>
                                            {
                                                new TaxDetail
                                                {
                                                    Qualifier = "VAT",
                                                    TaxPecentage = "19.00",
                                                    AdditionalInfo = order.Customer.VatNumber ?? "",
                                                }
                                            },
                                            Amounts = new List<AmountDetail>
                                            {
                                                new AmountDetail
                                                {
                                                    Qualifier = OrdersQualifiers.TOTAL_LINE_ITEMS_AMOUNT,
                                                    Amount = order.Invoices.FirstOrDefault()?.TotalAmount.ToString("F2"),
                                                    Currency = order.Invoices.FirstOrDefault()?.Currency ?? "EUR"
                                                },
                                                new AmountDetail
                                                {
                                                    Qualifier = OrdersQualifiers.TAX_AMOUNT,
                                                    Amount = "19.00", //TODO: take from odoo
                                                    Currency = order.Invoices.FirstOrDefault()?.Currency
                                                }
                                            },
                                            Items = OriginalMessage.Items.Select(i => new InvoicItemInfo
                                            {
                                                ItemPosition = i.ItemPosition,
                                                ItemNumbers = i.ItemNumbers.Select(n => new InvoicItemNumber{
                                                    Qualifier = n.Qualifier,
                                                    ItemNumberValue = n.ItemNumberValue
                                                }).ToList(),
                                                Quantity = i.Quantity,
                                                Amount = i.AmountDetails,

                                            }).ToList(),


                                        }
                                    },
                                    Summary = new InvoicSummarySection
                                    {
                                        Amounts = new List<AmountDetail>
                                        {
                                            new AmountDetail
                                            {
                                                Qualifier = OrdersQualifiers.TOTAL_LINE_ITEMS_AMOUNT,
                                                Amount = order.Invoices.FirstOrDefault()?.TotalAmount.ToString("F2"),
                                                Currency = order.Invoices.FirstOrDefault()?.Currency ?? "EUR"
                                            }
                                        },
                                        Tax = new List<TaxDetail>
                                        {
                                            new TaxDetail
                                            {
                                                Qualifier = "VAT",
                                                TaxPecentage = "19.00", //TODO: take from odoo
                                                AdditionalInfo = order.Customer.VatNumber ?? "",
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