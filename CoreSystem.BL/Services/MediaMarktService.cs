using CoreSystem.BL.Interfaces;
using CoreSystem.BL.Mapper;
using CoreSystem.DAL.Context.Context;
using CoreSystem.Shared.Common;
using CoreSystem.Shared.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class MediaMarktService
    {
        private readonly AppDbContext dbContext;
        private readonly OdooService odooService ;
        private readonly AurebusSFTPClient aurebusSFTP;
        private readonly MarketplacesServices marketplacesServices;
        private readonly OrderService orderService;

        public MediaMarktService(AppDbContext dbContext, OdooService odooService, AurebusSFTPClient aurebusSFTP, MarketplacesServices marketplacesServices, OrderService orderService)
        {
            this.dbContext = dbContext;
            this.odooService = odooService;
            this.aurebusSFTP = aurebusSFTP;
            this.marketplacesServices = marketplacesServices;
            this.orderService = orderService;
            Task.Run(odooService.EnsureConfiguredAsync);
        }

        /// <summary>
        /// get orders messages from AS2 server -> map to MPOrderDTO -> save to DB -> in the cron job (get from dB -> save in Odoo) -> move file to archive folder in AS2 server
        /// </summary>
        /// <param name="fromDate"></param>
        /// <returns></returns>
        public async Task<Result> ProcessOrdersAsync()
        {
            try
            {
                var ordersResult = await aurebusSFTP.GetOrdersAsync();
                if (!ordersResult.IsSuccess)
                {
                    return Result.Failure(ordersResult.ErrorMessage);
                }
                var orders = ordersResult.Data;

                var mappedOrders = ORDERSMaping.MapFromSftpServer(orders);
                if (mappedOrders.Count == 0)
                {
                    return Result.Failure("No orders to process.");
                }
                await marketplacesServices.CreateOrdersFromMarketplaceAsync(mappedOrders);
                // Move processed files to archive
                foreach (var mappedOrder in mappedOrders)
                {
                    var moveResult = aurebusSFTP.MoveFileToArchiveAsync(mappedOrder.OrderNumber);
                }
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        /// <summary>
        /// get orders refs with a status SentToOdoo from db -> get these orders from odoo including their corresponding confirming data (whether comfirmed or calceled) -> 
        /// send these order to AS2 server as order response messages -> set DB status to OrderResponseSent
        /// </summary>
        /// <param name="fromDate"></param>
        /// <returns></returns>
        public async Task<Result> ProcessOrderResponsesAsync()
        {
            var ordersNumbers = await orderService.GetOdooIdsForOrdersByStatusAsync(MediaMarktOrderMessageStatus.SentToOdoo);
            if (ordersNumbers == null || ordersNumbers.Count == 0)
            {
                return Result.Success();
            }
            if (!await odooService.AuthenticateAsync())
                return Result.Failure("Authentication to Odoo failed");

            var odooOrders = await odooService.GetOrdersByNumberAsync(ordersNumbers);
            if (odooOrders == null || odooOrders.Count == 0)
            {
                return Result.Failure("No orders found in Odoo.");
            }
            var orderResponses = ORDRSPMaping.MapToOrderResponses(odooOrders);
            var spftpResult = await aurebusSFTP.SaveOrderResponses(orderResponses);
            if (!spftpResult.IsSuccess)
            {
                return Result.Failure(spftpResult.ErrorMessage);
            }
            // Update DB status to OrderResponseSent
            foreach (var oodooOrder in odooOrders)
            {
                var updateResult = await orderService.UpdateOrderStatusAsync(oodooOrder.OrderNumber, MediaMarktOrderMessageStatus.OrderResponseSent);
            }

            return Result.Success();

        }

        /// <summary>
        /// get orders refs with status OrderResponseSent -> get them from odoo -> send these orders to AS2 server as invoice messages -> set DB status to OrderInvoicSent
        /// </summary>
        /// <param name="fromDate"></param>
        /// <returns></returns>
        public async Task<Result> ProcessInvoiceAsync()
        {
            var odooIds = await orderService.GetOdooIdsForOrdersByStatusAsync(MediaMarktOrderMessageStatus.OrderResponseSent);
            if (odooIds == null || odooIds.Count == 0)
            {
                return Result.Success();
            }
            if (!await odooService.AuthenticateAsync())
                return Result.Failure("Authentication to Odoo failed");

            var odooOrders = await odooService.GetOrdersByNumberAsync(odooIds);
            odooOrders = odooOrders.Where(o => o.OdooOrderStatus == OdooOrderStatus.invoiced).ToList();
            if (odooOrders == null || odooOrders.Count == 0)
            {
                return Result.Failure("No invoiced orders found in Odoo.");
            }
            var invoices = INVOICEMapping.MapFromOrder(odooOrders);
            var sftpResult = await aurebusSFTP.SaveInvioc(invoices);
            if (!sftpResult.IsSuccess)
            {
                return Result.Failure(sftpResult.ErrorMessage);
            }
            // Update DB status to OrderInvoicSent
            foreach (var odooOrder in odooOrders)
            {
                var updateResult = await orderService.UpdateOrderStatusAsync(odooOrder.OrderNumber, MediaMarktOrderMessageStatus.OrderInvoicSent);
                if (!updateResult.IsSuccess)
                {
                    return Result.Failure($"Failed to update status for order {odooOrder.OrderNumber}: {updateResult.ErrorMessage}");
                }
            }
            return Result.Success(); 
        }

        /// <summary>
        /// get orders refs with status OrderInvoicSent from DB -> get them from Odoo -> map to Disadv messages -> send these messages to AS2 server -> set DB status to OrderDisadvSent
        /// </summary>
        /// <param name="fromDate"></param>
        /// <returns></returns>
        public async Task<Result> ProcessDisadvAsync()
        {
            var odooIds = await orderService.GetOdooIdsForOrdersByStatusAsync(MediaMarktOrderMessageStatus.OrderDisadvSent);
            if (odooIds == null || odooIds.Count == 0)
            {
                return Result.Success();
            }
            if (!await odooService.AuthenticateAsync())
                return Result.Failure("Authentication to Odoo failed");

            var odooOrders = await odooService.GetOrdersByNumberAsync(odooIds);
            odooOrders = odooOrders.Where(o => o.OdooOrderStatus == OdooOrderStatus.invoiced).ToList(); //TODO: delivery data available only
            if (odooOrders == null || odooOrders.Count == 0)
            {
                return Result.Failure("No invoiced orders found in Odoo.");
            }
            var invoices = DESADVMaping.MapFromOrder(odooOrders);
            var sftpResult = await aurebusSFTP.SaveDisadv(invoices);
            if (!sftpResult.IsSuccess)
            {
                return Result.Failure(sftpResult.ErrorMessage);
            }
            // Update DB status to OrderInvoicSent
            foreach (var odooOrder in odooOrders)
            {
                var updateResult = await orderService.UpdateOrderStatusAsync(odooOrder.OrderNumber, MediaMarktOrderMessageStatus.OrderInvoicSent);
                if (!updateResult.IsSuccess)
                {
                    return Result.Failure($"Failed to update status for order {odooOrder.OrderNumber}: {updateResult.ErrorMessage}");
                }
            }
            return Result.Success();
        }
    }
}
