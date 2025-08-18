using CoreSystem.BL.Interfaces;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class OttoServices : IMaketplaceService
    {
        private readonly OttoApiClient ottoApiClient;
        private readonly OdooService odooService;
        private readonly AppDbContext dbContext;

        public OttoServices(OttoApiClient ottoApiClient, OdooService odooService, AppDbContext dbContext)
        {
            this.ottoApiClient = ottoApiClient;
            this.odooService = odooService;
            this.dbContext = dbContext;
        }

        public async Task<Result> CreateProduct(MPProductDTO product)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<List<MPCustomerDTO>>> GetCustomers()
        {
            //var result = await ottoApiClient.();
            //if (!result.IsSuccess)
            //{
            //    return Result<List<MPCustomerDTO>>.Failure(result.ErrorMessage);
            //}

            //var data = OttoMapper.MapCustomerDto(result.Data);
            //return Result<List<MPCustomerDTO>>.Success(data);
            throw new NotImplementedException();
        }

        public async Task<Result<List<MPOrderDTO>>> GetOrders()
        {
            var accounts = await dbContext.tOttoAccounts.ToListAsync();
            List<MPOrderDTO> allOrders = new List<MPOrderDTO>();
            foreach (var account in accounts)
            {
                var ordersResult = await ottoApiClient.GetOrdersAsync(account);
                if (!ordersResult.IsSuccess)
                {
                    return Result<List<MPOrderDTO>>.Failure(ordersResult.ErrorMessage);
                }
                var orders = OttoMapper.MapToOrderDtoList(ordersResult.Data);
                foreach (var order in orders)
                {
                    order.kMarketplaceAccountId = account.Id;
                    order.kMarketplaceId = account.kMarketplaceId;
                    order.Customer.kAccountMarketplaceId = account.Id;
                    order.Customer.kMarketplaceId = account.kMarketplaceId;
                }
                allOrders.AddRange(orders);

            }
            return Result<List<MPOrderDTO>>.Success(allOrders);
        }

        public async Task<Result<List<MPProductDTO>>> GetProductsWithVariants()
        {
            var accounts = await dbContext.tOttoAccounts.ToListAsync();
            List<MPProductDTO> allProducts = new List<MPProductDTO>();
            foreach (var account in accounts)
            {
                var productsResult = await ottoApiClient.GetProductVariations(account);
                if (!productsResult.IsSuccess)
                {
                    return Result<List<MPProductDTO>>.Failure(productsResult.ErrorMessage);
                }
                var products = OttoMapper.MapToProductDto(productsResult.Data);
                foreach (var product in products)
                {
                    product.kMarketplaceAccountId = account.Id;
                    product.kMarketplaceId = (int)account.kMarketplaceId;
                }
                allProducts.AddRange(products);
            }
            return Result<List<MPProductDTO>>.Success(allProducts);
        }

        public async Task<Result> UpdateProduct(MPProductDTO product)
        {
            throw new NotImplementedException();
        }

        public async Task<Result> UpdateStock(List<MPProductStockDTO> productStock)
        {
            var quantityList = OttoMapper.MapToOttoProductVariantDtoList(productStock);
            var accounts = await dbContext.tOttoAccounts.ToListAsync();
            foreach (var account in accounts)
            {
                var result = await ottoApiClient.SetProductVariationQuantitiesAsync(account, quantityList);
                if (!result.IsSuccess)
                {
                    return Result.Failure(result.ErrorMessage);
                }
            }
            return Result.Success();
        }


    }
}
