using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class SupplierServices
    {
        private readonly SupplierRepository _repository;
        private readonly OdooMiddlewareService _odooService;
        private readonly IMapper _mapper;

        public SupplierServices(SupplierRepository repository, OdooMiddlewareService odooService , IMapper mapper)
        {
            _repository = repository;
            _odooService = odooService;
            _mapper = mapper;
        }


        public async Task<List<SupplierDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync().ToListAsync();
        }

        public async Task<SupplierDTO?> GetByIdAsync(int id)
        {
            var entity = await _repository.FindByIdAsync(id);
            return entity == null ? null : _mapper.Map<SupplierDTO>(entity);
        }

        public async Task<SupplierDTO?> GetByNameAsync(string name)
        {
            var entity = await _repository.FindByNameAsync(name);
            return entity == null ? null : _mapper.Map<SupplierDTO>(entity);
        }

        public Task<List<int?>> GetAllOdooIdsAsync()
        {
            return _repository.GetAllOdooIdsAsync();
        }

        public Task<int> CreateAsync(SupplierDTO supplier)
        {
            var entity = _mapper.Map<tSupplier>(supplier);
            return _repository.CreateAsync(entity);
        }
        public async Task<PaginatedDtoResult<SupplierDTO>> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            return await _repository.Search(page, pagesize, searchterm, OrderBy);
        }
        public Task<int> UpdateAsync(SupplierDTO supplier)
        {
            var entity = _mapper.Map<tSupplier>(supplier);
            return _repository.UpdateAsync(entity);
        }

        public Task<int> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }


        public async Task<List<SupplierDTO>?> GetAllFromOdooAsync()
        {
            if (!await _odooService.AuthenticateAsync()) return null;

            var result = await _odooService.CallMethodAsync("product.supplierinfo", "search_read", new object[]
            {
                new object[] {},
                new[] { "id", "name", "min_qty", "price" }
            });

            if (!result.HasValue) return null;

            return result.Value.EnumerateArray().Select(item => new SupplierDTO
            {
                Name = item.GetProperty("name").GetString(),
                Price = item.TryGetProperty("price", out var price) ? price.GetDouble() : 0,
                MinPurchaseQty = item.TryGetProperty("min_qty", out var qty) ? qty.GetInt32() : 0,
                OdooId = item.GetProperty("id").GetInt32(),
                Stock = 0
            }).ToList();
        }

        public async Task<(bool Success, string Message)> CreateSupplierInOdooAndDBAsync(SupplierDTO supplier)
        {
            if (!await _odooService.AuthenticateAsync()) return (false, "Authentication to Odoo failed");

            var partnerFields = new Dictionary<string, object>
            {
                { "name", supplier.Name },
                { "supplier_rank", 1 },
                { "is_company", true }
            };

            var partnerId = await _odooService.CreateRecordAsync("res.partner", partnerFields);
            if (!partnerId.HasValue) return (false, "Failed to create supplier partner in Odoo");

            var supplierFields = new Dictionary<string, object>
            {
                { "display_name", supplier.Name },
                { "price", supplier.Price ?? 0 },
                { "min_qty", supplier.MinPurchaseQty ?? 0 },
                { "delay", 1 },
                { "currency_id", 1 },
                { "partner_id", partnerId.Value },
            };

            var recordId = await _odooService.CreateRecordAsync("product.supplierinfo", supplierFields);
            if (!recordId.HasValue) return (false, "Failed to create supplier info in Odoo");

            supplier.OdooId = partnerId.Value;
            await _repository.CreateAsync(_mapper.Map<tSupplier>(supplier));

            return (true, $"Supplier created with Odoo ID {partnerId.Value}");
        }

        public async Task<(bool Success, string Message)> CreateSupplierInOdooAsync(SupplierDTO supplier)
        {
            if (!await _odooService.AuthenticateAsync()) return (false, "Authentication to Odoo failed");

            var partnerFields = new Dictionary<string, object>
            {
                { "name", supplier.Name },
                { "supplier_rank", 1 },
                { "is_company", true }
            };

            var partnerId = await _odooService.CreateRecordAsync("res.partner", partnerFields);
            if (!partnerId.HasValue) return (false, "Failed to create supplier partner in Odoo");

            var supplierFields = new Dictionary<string, object>
            {
                { "display_name", supplier.Name },
                { "price", supplier.Price ?? 0 },
                { "min_qty", supplier.MinPurchaseQty ?? 0 },
                { "delay", 1 },
                { "currency_id", 1 },
                { "partner_id", partnerId.Value },
            };

            var recordId = await _odooService.CreateRecordAsync("product.supplierinfo", supplierFields);
            if (!recordId.HasValue) return (false, "Failed to create supplier info in Odoo");

            //supplier.OdooId = partnerId.Value;
            //await _repository.CreateAsync(_mapper.Map<tSupplier>(supplier));

            return (true, $"Supplier created with Odoo ID {partnerId.Value}");
        }


        public async Task<(bool Success, string Message)> UpdateSupplierInOdooAndDBAsync(int id, SupplierDTO supplier)
        {
            if (id != supplier.Id) return (false, "ID mismatch");

            var dbSupplier = await _repository.FindByIdAsync(id);
            if (dbSupplier == null) return (false, "Supplier not found");
            _mapper.Map(supplier, dbSupplier);


            if (!await _odooService.AuthenticateAsync()) return (false, "Failed to authenticate with Odoo");

            var updateInfo = new Dictionary<string, object>
            {
                { "display_name", supplier.Name },
                { "price", supplier.Price },
                { "min_qty", supplier.MinPurchaseQty },
                { "delay", 1 },
                { "currency_id", 1 },
                { "partner_id", supplier.OdooId }
            };


            var updated = await _odooService.UpdateRecordAsync("product.supplierinfo", supplier.OdooId ?? 0, updateInfo);
            if (!updated) return (false, "Failed to update supplier in Odoo");
            await _repository.UpdateAsync(dbSupplier);
            return (true, "Supplier updated");
        }

        public async Task<(bool Success, string Message)> UpdateSupplierInOdooAsync(int id, SupplierDTO supplier)
        {
            if (id != supplier.Id) return (false, "ID mismatch");

            var dbSupplier = await _repository.FindByIdAsync(id);
            if (dbSupplier == null) return (false, "Supplier not found");
            _mapper.Map(supplier, dbSupplier);


            if (!await _odooService.AuthenticateAsync()) return (false, "Failed to authenticate with Odoo");

            var updateInfo = new Dictionary<string, object>
            {
                { "display_name", supplier.Name },
                { "price", supplier.Price },
                { "min_qty", supplier.MinPurchaseQty },
                { "delay", 1 },
                { "currency_id", 1 },
                { "partner_id", supplier.OdooId }
            };


            var updated = await _odooService.UpdateRecordAsync("product.supplierinfo", supplier.OdooId ?? 0, updateInfo);
            if (!updated) return (false, "Failed to update supplier in Odoo");
            //await _repository.UpdateAsync(dbSupplier);
            return (true, "Supplier updated");
        }
        public async Task<(bool Success, string Message)> DeleteSupplierInOdooAndDBAsync(int id)
        {
            var dbSupplier = await _repository.FindByIdAsync(id);
            if (dbSupplier == null) return (false, "Supplier not found");

            await _repository.DeleteAsync(id);

            if (dbSupplier.kOdooReference <= 0 || !await _odooService.AuthenticateAsync())
                return (true, "Supplier deleted locally");

            var searchResult = await _odooService.CallMethodAsync("product.supplierinfo", "search", new object[]
            {
                new object[] { new object[] { "partner_id", "=", dbSupplier.kOdooReference ?? 0 } }
            });

            if (searchResult.HasValue)
            {
                foreach (var supplierId in searchResult.Value.EnumerateArray().Select(i => i.GetInt32()))
                {
                    await _odooService.DeleteRecordAsync("product.supplierinfo", supplierId);
                }
            }

            await _odooService.DeleteRecordAsync("res.partner", dbSupplier.kOdooReference ?? 0);
            return (true, "Supplier and related records deleted");
        }

        public async Task<(bool Success, string Message)> DeleteSupplierInOdooAsync(int id)
        {
            var dbSupplier = await _repository.FindByIdAsync(id);
            if (dbSupplier == null) return (false, "Supplier not found");

            //await _repository.DeleteAsync(id);

            if (dbSupplier.kOdooReference <= 0 || !await _odooService.AuthenticateAsync())
                return (true, "Supplier deleted locally");

            var searchResult = await _odooService.CallMethodAsync("product.supplierinfo", "search", new object[]
            {
                new object[] { new object[] { "partner_id", "=", dbSupplier.kOdooReference ?? 0 } }
            });

            if (searchResult.HasValue)
            {
                foreach (var supplierId in searchResult.Value.EnumerateArray().Select(i => i.GetInt32()))
                {
                    await _odooService.DeleteRecordAsync("product.supplierinfo", supplierId);
                }
            }

            await _odooService.DeleteRecordAsync("res.partner", dbSupplier.kOdooReference ?? 0);
            return (true, "Supplier and related records deleted");
        }


        public async Task UpdateOdooPartnerIdAsync(int supplierId, int odooPartnerId)
        {
            await _repository.UpdateOdooPartnerIdAsync(supplierId, odooPartnerId);
        }
        public async Task<List<SupplierDTO>> GetSuppliersBatchAsync(int skip, int take)
        {
            return await _repository.GetSuppliersBatchAsync(skip, take);
        }

    }
}
