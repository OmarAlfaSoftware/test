using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class OdooInvoiceServices
    {
        private readonly InvoiceService _InvoiceServices;
        private readonly OrderService _OrderServices; // Assuming you have an OrderServices to fetch order details
        public OdooService _OdooService { get; set; } 
        public OdooInvoiceServices(InvoiceService invoiceServices, OdooService odooService,OrderService orderService)
        {
            _InvoiceServices = invoiceServices;
            _OdooService = odooService;
            _OrderServices = orderService; // Initialize OrderServices
        }
        public async Task SyncInvoicesFromOdooAsync(DateTime fromDate)
        {
            try
            {
                // 1️⃣ Get invoice IDs from Odoo
                var invoiceIds = await _OdooService.GetInvoiceIdsAsync(fromDate);
                if (invoiceIds == null || !invoiceIds.Any())
                {
                    Console.WriteLine("⚠ No invoices found for the given date range.");
                    return;
                }

                // 2️⃣ Loop through invoices and fetch Base64 + details
                foreach (var invoiceId in invoiceIds)
                {
                    try
                    {
                        var fields = new[] { "name", "invoice_origin" }; // 'name' = invoice number, 'invoice_origin' = order name
                        var records = await _OdooService.CallMethodAsync<List<Dictionary<string, object>>>(
                            "account.move",
                            "read",
                            new object[] { new object[] { invoiceId }, fields }
                        );

                        string invoiceNumber = (records != null && records.Count > 0 && records[0].ContainsKey("name"))
                            ? records[0]["name"]?.ToString()
                            : $"INV-{invoiceId}";

                        string orderName = (records != null && records.Count > 0 && records[0].ContainsKey("invoice_origin"))
                            ? records[0]["invoice_origin"]?.ToString()
                            : null;

                        

                        // Fetch Base64 PDF
                        var base64Dict = await _OdooService.GetInvoicesBase64Async(new[] { invoiceId });
                        string base64Pdf = base64Dict[invoiceId];

                        // 3️⃣ Check if exists in DB
                        var existing = await _InvoiceServices.GetByNumber(invoiceNumber); // you need to add this method in repo


                        if (existing != null)
                        {
                            // Update existing
                            existing.InvoiceNumber = invoiceNumber;
                            existing.PdfBase64 = base64Pdf;
                            existing.CreatedAt = DateTimeOffset.UtcNow;

                            await _InvoiceServices.UpdateAsync(existing);
                            Console.WriteLine($"✅ Updated invoice {invoiceNumber} (Odoo ID: {invoiceId})");
                        }
                        else
                        {
                            var order = await _OrderServices.GetOrderByNumberAsync(orderName); // Assuming you have a method to get order by name
                            // Create new
                            var newInvoice = new InvoiceFileDto
                            {
                                InvoiceNumber = invoiceNumber,
                                PdfBase64 = base64Pdf,
                                OdooInvoiceId = invoiceId,
                                CreatedAt = DateTimeOffset.UtcNow,
                                OrderId = order.Id // set if you have a relation
                            };

                            await _InvoiceServices.CreateAsync(newInvoice);
                            Console.WriteLine($"➕ Added new invoice {invoiceNumber} (Odoo ID: {invoiceId})");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"✗ Failed to process invoice {invoiceId}: {ex.Message}");
                    }
                }

                Console.WriteLine("✅ Invoice sync completed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error syncing invoices: {ex.Message}");
            }
        }

    }
}
