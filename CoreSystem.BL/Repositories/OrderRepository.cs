using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Services;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Common;
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class OrderRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public OrderRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<OrderDTO>> GetAllOrdersAsync()
        {
            return await _context.tOrders
                .AsNoTracking() 
                .Include(o => o.kCustomer) 
                .ThenInclude(c => c.tCustomerAddresses) 
                .Include(o => o.kPaymentMethod) 
                .Include(o => o.kOrderAddress) 
                .ProjectTo<OrderDTO>(_mapper.ConfigurationProvider) 
                .ToListAsync();
        }


        public async Task<List<int?>> GetOdooIdsForOrdersSentToOdooAsync()
        {
            // Fetch the odooIds for orders with OrderResponseStatus = SentToOdoo (SentToOdoo = 2)
            var sentToOdooStatus = (int)MediaMarktOrderMessageStatus.SentToOdoo;

            return await _context.tOrders
                .AsNoTracking() // No tracking since we don't need to modify the data
                .Where(o => o.OrderResponseStatus == sentToOdooStatus) // Filter by the SentToOdoo status
                .Select(o => o.kOdooReference) // Select only the OdooId
                .ToListAsync();
        }

        public async Task<List<string>> GetOdooIdsForOrdersByStatusAsync(MediaMarktOrderMessageStatus status)
        {
            // Get the integer value of the provided enum
            var statusValue = (int)status;

            return await _context.tOrders
                .AsNoTracking() // No tracking since we don't need to modify the data
                .Where(o => o.OrderResponseStatus == statusValue) // Filter by the provided enum status
                .Select(o => o.sOrderNumber) // Select only the OdooId (or kOdooReference)
                .ToListAsync();
         }



        public async Task<OrderDTO?> GetOrderByNumberAsync(string orderNumber)
        {
            return await _context.tOrders
                .Include(o => o.kCustomer)
                .Include(o => o.kPaymentMethod)
                .Where(o => o.sOrderNumber == orderNumber)
                .ProjectTo<OrderDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<Result> UpdateOrderStatusAsync(string orderNumber, MediaMarktOrderMessageStatus status)
        {
            var order = await _context.tOrders
                .FirstOrDefaultAsync(o => o.sOrderNumber == orderNumber);
            if (order == null)
            {
                return Result.Failure($"Order with OrderNumber {orderNumber} not found.");
            }
            order.OrderResponseStatus = (int)status;
            _context.tOrders.Update(order);
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0 ? Result.Success() : Result.Failure("Failed to update order status.");
        }

        public async Task<Result> UpdateOrderStatusAndOdooIdAsync(string orderNumber, MediaMarktOrderMessageStatus status, int odooId)
        {
            var order = await _context.tOrders
                .FirstOrDefaultAsync(o => o.sOrderNumber == orderNumber);
            if (order == null)
            {
                return Result.Failure($"Order with OrderNumber {orderNumber} not found.");
            }
            order.OrderResponseStatus = (int)status;
            order.kOdooReference = odooId;
            _context.tOrders.Update(order);
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0 ? Result.Success() : Result.Failure("Failed to update order status.");
        }


        public async Task<bool> OrderExistsAsync(string orderNumber)
        {
            return await _context.tOrders
                .AnyAsync(o => o.sOrderNumber == orderNumber);
        }

        public async Task<int> CreateOrderAsync(tOrder order)
        {
            _context.tOrders.Add(order);
            var AffectedRows = await _context.SaveChangesAsync();
            return AffectedRows> 0 ? order.kOrderId : 0; 
        }

        public async Task<List<OrderDTO>> GetOrdersWithoutOdooIdAsync()
        {
            return await _context.tOrders
                .Where(o => o.kOdooReference == null || o.kOdooReference == 0)
                .Include(o => o.kCustomer) // Navigation property
                    .ThenInclude(c => c.tCustomerAddresses)
                .Include(o => o.tOrderPositions) // Navigation property
                .Include(o => o.kOrderAddress) // Navigation property
                .ProjectTo<OrderDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }


        public async Task<PaginatedDtoResult<OrderDTO>> Search(int page, int pageSize, string? searchterm, string? orderBy)
        {
            Expression<Func<tOrder, bool>> filter =
                string.IsNullOrWhiteSpace(searchterm)
                    ? null
                    : p => p.sOrderNumber.ToLower().Contains(searchterm.ToLower());

            if (!string.IsNullOrWhiteSpace(searchterm))
            {
                filter = p =>
                    // Search in order number
                    p.sOrderNumber.ToLower().Contains(searchterm) ||

                    // Search in status name
                    (p.iOrderStatus == (int)OrderStatus.payment_pending && "payment pending".Contains(searchterm)) ||
                    (p.iOrderStatus == (int)OrderStatus.paid && "paid".Contains(searchterm)) ||
                    (p.iOrderStatus == (int)OrderStatus.cancel && "cancel".Contains(searchterm)) ||
                    (p.iOrderStatus == (int)OrderStatus.refunded && "refunded".Contains(searchterm)) ||
                    (p.iOrderStatus == (int)OrderStatus.draft && "draft".Contains(searchterm));
            }

            Expression<Func<tOrder, object>> orderByExpression = orderBy?.ToLower() switch
            {
                "name" => p => p.sOrderNumber,
                "id" => p => p.kCustomerId,
                _ => null
            };

            var result = await new PaginationHelper(_mapper).GetPaginatedDtoAsync<tOrder, OrderDTO>(
                _context.tOrders.AsQueryable(),
                _mapper,
                page: page,
                pageSize: pageSize,
                filter: filter,
                orderBy: orderByExpression,
                descending: true
            );

            return result;
        }

        public async Task<bool> UpdateOrderAsync(tOrder order)
        {
            _context.tOrders.Update(order);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            var order = await _context.tOrders.FindAsync(orderId);
            if (order == null) return false;

            _context.tOrders.Remove(order);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<tOrder>> GetOrdersByMarketplaceIdAsync(int marketplaceId)
        {
            return await _context.tOrders
                .Where(o => o.kMarketplaceAccountId == marketplaceId)
                .ToListAsync();
        }
    }
}
