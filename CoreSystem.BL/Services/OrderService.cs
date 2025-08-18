using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Common;
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly OdooMiddlewareService _odooService;
        private readonly IMapper _mapper;
        public OrderService(OrderRepository orderRepository, OdooMiddlewareService odooService , IMapper mapper)
        {
            _orderRepository = orderRepository;
            _odooService = odooService;
            _mapper = mapper;
        }

        public async Task<List<OrderDTO>> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }


        public async Task<List<int?>>GetOdooIdsForOrdersSentToOdooAsync()
        {
            return await _orderRepository.GetOdooIdsForOrdersSentToOdooAsync();
        }

        public async Task<List<string>> GetOdooIdsForOrdersByStatusAsync(MediaMarktOrderMessageStatus status)
        {
            return await _orderRepository.GetOdooIdsForOrdersByStatusAsync(status);
        }

        public async Task<Result> UpdateOrderStatusAsync(string orderNumber , MediaMarktOrderMessageStatus status)
        {
            return await _orderRepository.UpdateOrderStatusAsync(orderNumber, status);
        }

        public async Task<Result> UpdateOrderStatusAndOdooIdAsync(string orderNumber , MediaMarktOrderMessageStatus status, int odooId)
        {
            return await _orderRepository.UpdateOrderStatusAndOdooIdAsync(orderNumber, status, odooId);
        }

        public async Task<OrderDTO> GetOrderByNumberAsync(string orderNumber)
        {
            var order = await _orderRepository.GetOrderByNumberAsync(orderNumber);
            if (order == null)
                throw new KeyNotFoundException($"Order with OrderNumber {orderNumber} not found.");
            return order;
        }

        public async Task<bool> OrderExistsAsync(string orderNumber)
        {
            return await _orderRepository.OrderExistsAsync(orderNumber);
        }

        public async Task<int> CreateOrderAsync(OrderDTO order)
        {
            if (await _orderRepository.OrderExistsAsync(order.OrderNumber))
                throw new InvalidOperationException($"Order with OrderNumber {order.OrderNumber} already exists.");


            var entity = _mapper.Map<tOrder>(order);
            return await _orderRepository.CreateOrderAsync(entity);
        }

        public async Task<List<OrderDTO>> GetOrdersWithoutOdooIdAsync()
        {
            return await _orderRepository.GetOrdersWithoutOdooIdAsync();

        }

        public async Task<PaginatedDtoResult<OrderDTO>> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            return await _orderRepository.Search(page, pagesize, searchterm, OrderBy);
        }

        public async Task<bool> UpdateOrderAsync(OrderDTO order)
        {
            var existingOrder = await _orderRepository.GetOrderByNumberAsync(order.OrderNumber);
            if (existingOrder == null)
                throw new KeyNotFoundException($"Order with OrderNumber {order.OrderNumber} not found.");
            var entity = _mapper.Map<tOrder>(order);
            var updated = await _orderRepository.UpdateOrderAsync(entity);
            return updated;
        }

        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            var order = await _orderRepository.GetOrderByNumberAsync(orderId.ToString());
            if (order == null)
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");
            return await _orderRepository.DeleteOrderAsync(orderId);
        }

        public async Task<List<OrderDTO>> GetOrdersByMarketplaceIdAsync(int marketplaceId)
        {
            return (await _orderRepository.GetAllOrdersAsync())
                                   .Where(o => o.kMarketplaceAccountId == marketplaceId)
                                   .Select(o => o).ToList();
        }

        public async Task<List<string>> GetAllOrderNumbers()
        {
            return (await _orderRepository.GetAllOrdersAsync()).Select(o => o.OrderNumber).ToList();
        }

        public async Task<List<object>> SyncOrdersFromOdooAsync()
        {
            var authenticated = await _odooService.AuthenticateAsync();
            if (!authenticated)
                throw new Exception("Authentication to Odoo failed");

            var result = await _odooService.CallMethodAsync("purchase.order", "search_read", new object[]
            {
                new object[] {}, // No filter
                new string[] { "id", "name", "state" }
            });

            if (!result.HasValue)
                throw new Exception("Failed to sync orders from Odoo");

            var orders = new List<object>();
            foreach (var item in result.Value.EnumerateArray())
            {
                orders.Add(new
                {
                    Id = item.GetProperty("id").GetInt32(),
                    Name = item.GetProperty("name").GetString(),
                    State = item.GetProperty("state").GetString()
                });
            }

            return orders;
        }

        public async Task<int?> CreateOrderInOdooAsync(OrderDTO order)
        {
            var authenticated = await _odooService.AuthenticateAsync();
            if (!authenticated)
                throw new Exception("Authentication to Odoo failed");

            var fields = new
            {
                name = order.OrderNumber,
                state = "draft",
                date_order = order.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var recordId = await _odooService.CreateRecordAsync("purchase.order", fields);
            if (!recordId.HasValue)
                throw new Exception("Failed to create order in Odoo");

            return recordId.Value;
        }

        public async Task<bool> UpdateOrderInOdooAsync(int odooId, OrderDTO order)
        {
            var authenticated = await _odooService.AuthenticateAsync();
            if (!authenticated)
                throw new Exception("Authentication to Odoo failed");

            var fields = new
            {
                name = order.OrderNumber,
                state = "sent",
                date_order = order.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var success = await _odooService.UpdateRecordAsync("purchase.order", odooId, fields);
            if (!success)
                throw new Exception("Failed to update order in Odoo");

            return true;
        }

        public async Task<bool> DeleteOrderInOdooAsync(int odooId)
        {
            var authenticated = await _odooService.AuthenticateAsync();
            if (!authenticated)
                throw new Exception("Authentication to Odoo failed");

            var success = await _odooService.DeleteRecordAsync("purchase.order", odooId);
            if (!success)
                throw new Exception("Failed to delete order in Odoo");

            return true;
        }


    }
}
