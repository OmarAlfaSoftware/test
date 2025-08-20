using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class CategoryService
    {
        private readonly CategoryRepository _repository;
        private readonly OdooMiddlewareService _odooService;

        public CategoryService(CategoryRepository repository, OdooMiddlewareService odooService)
        {
            _repository = repository;
            _odooService = odooService;
        }

        public IQueryable<CategoryDto> GetAll()
        {
            return _repository.GetAll();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<CategoryDto?> GetByNameAsync(string name)
        {
            return await _repository.GetByNameAsync(name);
        }

        public async Task<PaginatedDtoResult<CategoryDto>> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            return await _repository.Search(page, pagesize, searchterm, OrderBy);
        }
        public async Task<List<CategoryDto>> SearchCategoriesAsync(string searchTerm)
        {
            // Ensure search term is not empty or null
            if (string.IsNullOrEmpty(searchTerm))
                throw new ArgumentException("Search term cannot be empty.");

            // Fetch matching categories from the repository
            var categories = await _repository.GetCategoriesBySearchTermAsync(searchTerm);
            return categories;
        }


        public async Task<CategoryDto?> GetByNameAndParentIdAsync(string name, int parentId)
        {
            return await _repository.GetByNameAndParentIdAsync(name, parentId);
        }

        public async Task<int?> GetCategoryIdByOdooReferenceAsync(int odooId)
        {
            return await _repository.GetCategoryIdByOdooReferenceAsync(odooId);
        }

        public async Task<HashSet<int>> GetAllOdooCategoryIdsAsync()
        {
            return await _repository.GetAllOdooCategoryIdsAsync();
        }
        public async Task<int> CreateCategoryInOdooAndDBAsync(CategoryDto category)
        {
            int localId = 0;
            int? odooId = null;

            try
            {
                var authenticated = await _odooService.AuthenticateAsync();
                if (!authenticated)
                    throw new Exception("Odoo authentication failed");
                if (!category.OdooId.HasValue)
                {
                    // Check if category already exists in Odoo
                    var fields = new { name = category.Name, parent_id = category.UpperCategoryId };
                    odooId = await _odooService.CreateRecordAsync("product.category", fields);
                    if (!odooId.HasValue)
                        return 0;
                }

                category.OdooId = odooId > 0 ? odooId : category.OdooId;
                var existingCategory = await GetCategoryIdByOdooReferenceAsync(category.OdooId ?? 0);
                if (existingCategory.HasValue)
                {
                    return existingCategory ?? 0;
                }
                // Create in DB
                localId = await _repository.AddAsync(new CategoryDto
                {
                    Name = category.Name,
                    UpperCategoryId = category.UpperCategoryId ?? null,
                    OdooId = category.OdooId,

                });

                return localId;
            }
            catch (Exception ex)
            {
                // Rollback Odoo if DB creation fails
                if (odooId.HasValue)
                    await _odooService.DeleteRecordAsync("product.category", odooId.Value);

                if (localId > 0)
                    await _repository.DeleteAsync(localId);

                return 0; // Indicate failure
            }
        }

        public async Task<int> CreateCategoryInOdooAsync(CategoryDto category)
        {
            int localId = 0;
            int? odooId = null;

            try
            {
                var authenticated = await _odooService.AuthenticateAsync();
                if (!authenticated)
                    throw new Exception("Odoo authentication failed");
                if (!category.OdooId.HasValue)
                {
                    // Check if category already exists in Odoo
                    var fields = new { name = category.Name, parent_id = category.UpperCategoryId };
                    odooId = await _odooService.CreateRecordAsync("product.category", fields);
                    if (!odooId.HasValue)
                        return 0;
                }

                category.OdooId = odooId > 0 ? odooId : category.OdooId;
                //var existingCategory = await GetCategoryIdByOdooReferenceAsync(category.OdooId ?? 0);
                //if (existingCategory.HasValue)
                //{
                //    return existingCategory ?? 0;
                //}
                //// Create in DB
                //localId = await _repository.AddAsync(new CategoryDto
                //{
                //    Name = category.Name,
                //    UpperCategoryId = category.UpperCategoryId ?? null,
                //    OdooId = category.OdooId,

                //});

                return category.OdooId ?? 0;
            }
            catch (Exception ex)
            {
                // Rollback Odoo if DB creation fails
                if (odooId.HasValue)
                    await _odooService.DeleteRecordAsync("product.category", odooId.Value);

                if (localId > 0)
                    await _repository.DeleteAsync(localId);

                return 0; // Indicate failure
            }
        }


        public async Task<int> CreateCategoryAsync(CategoryDto category)
        {
            int localId = 0;
            int? odooId = null;

            try
            {
                //var authenticated = await _odooService.AuthenticateAsync();
                //if (!authenticated)
                //    throw new Exception("Odoo authentication failed");
                //if(!category.OdooId.HasValue)
                //{
                //    // Check if category already exists in Odoo
                //    var fields = new { name = category.Name, parent_id = category.UpperCategoryId };
                //    odooId = await _odooService.CreateRecordAsync("product.category", fields);
                //    if (!odooId.HasValue)
                //        return 0;
                //}

                //category.OdooId = odooId > 0 ? odooId : category.OdooId;
                //var existingCategory = await GetCategoryIdByOdooReferenceAsync(category.OdooId ?? 0);
                //if (existingCategory.HasValue)
                //{
                //    return existingCategory ?? 0;
                //}
                // Create in DB
                localId = await _repository.AddAsync(new CategoryDto
                {
                    Name = category.Name,
                    UpperCategoryId = category.UpperCategoryId ?? null,
                    OdooId = category.OdooId,
                    
                });

                return localId;
            }
            catch (Exception ex)
            {
                // Rollback Odoo if DB creation fails
                if (odooId.HasValue)
                    await _odooService.DeleteRecordAsync("product.category", odooId.Value);

                if (localId > 0)
                    await _repository.DeleteAsync(localId);

                return 0; // Indicate failure
            }
        }

        public async Task<bool> UpdateCategoryAsync(CategoryDto category)
        {
            var dbCategory = _repository.GetAll().FirstOrDefault(c => c.ProductCategoryId == category.ProductCategoryId);
            if (dbCategory == null)
                return false;

            // Update locally
            dbCategory.Name = category.Name;
            dbCategory.UpperCategoryId = category.UpperCategoryId ?? null;

            var dbResult = await _repository.UpdateAsync(dbCategory);
            if (dbResult <= 0)
                throw new Exception("Failed to update local category");

            // Update in Odoo
            //if (dbCategory.OdooId > 0)
            //{
            //    var authenticated = await _odooService.AuthenticateAsync();
            //    if (!authenticated)
            //        throw new Exception("Odoo authentication failed");

            //    var fields = new { name = category.Name, parent_id = category.UpperCategoryId };
            //    var success = await _odooService.UpdateRecordAsync("product.category", dbCategory.OdooId ?? 0, fields);

            //    if (!success)
            //        throw new Exception("Failed to update category in Odoo");
            //}

            return true;
        }

        public async Task<bool> UpdateCategoryInOdooAsync(CategoryDto category)
        {
            var dbCategory = _repository.GetAll().FirstOrDefault(c => c.ProductCategoryId == category.ProductCategoryId);
            //if (dbCategory == null)
            //    return false;

            //// Update locally
            //dbCategory.Name = category.Name;
            //dbCategory.UpperCategoryId = category.UpperCategoryId ?? null;

            //var dbResult = await _repository.UpdateAsync(dbCategory);
            //if (dbResult <= 0)
            //    throw new Exception("Failed to update local category");

            // Update in Odoo
            if (dbCategory.OdooId > 0)
            {
                var authenticated = await _odooService.AuthenticateAsync();
                if (!authenticated)
                    throw new Exception("Odoo authentication failed");

                var fields = new { name = category.Name, parent_id = category.UpperCategoryId };
                var success = await _odooService.UpdateRecordAsync("product.category", dbCategory.OdooId ?? 0, fields);

                if (!success)
                    throw new Exception("Failed to update category in Odoo");
            }

            return true;
        }



        public async Task<bool> UpdateCategoryInOdooAndDBAsync(CategoryDto category)
        {
            var dbCategory = _repository.GetAll().FirstOrDefault(c => c.ProductCategoryId == category.ProductCategoryId);
            if (dbCategory == null)
                return false;

            // Update locally
            dbCategory.Name = category.Name;
            dbCategory.UpperCategoryId = category.UpperCategoryId ?? null;

            var dbResult = await _repository.UpdateAsync(dbCategory);
            if (dbResult <= 0)
                throw new Exception("Failed to update local category");

            // Update in Odoo
            if (dbCategory.OdooId > 0)
            {
                var authenticated = await _odooService.AuthenticateAsync();
                if (!authenticated)
                    throw new Exception("Odoo authentication failed");

                var fields = new { name = category.Name, parent_id = category.UpperCategoryId };
                var success = await _odooService.UpdateRecordAsync("product.category", dbCategory.OdooId ?? 0, fields);

                if (!success)
                    throw new Exception("Failed to update category in Odoo");
            }

            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var dbCategory = await GetByIdAsync(id);
            if (dbCategory == null)
                return false;

            // Delete from Odoo if present
            //if (dbCategory.OdooId > 0)
            //{
            //    var authenticated = await _odooService.AuthenticateAsync();
            //    if (!authenticated)
            //        return false;

            //    var odooDeleted = await _odooService.DeleteRecordAsync("product.category", dbCategory.OdooId ?? 0);
            //    if (!odooDeleted)
            //        return false;
            //}
            var dbDeleted = await _repository.DeleteAsync(id);
            if (!dbDeleted)
                return false;

            return true;
        }

        public async Task<bool> DeleteCategoryInOdooAsync(int id)
        {
            var dbCategory = await GetByIdAsync(id);
            if (dbCategory == null)
                return false;

            // Delete from Odoo if present
            if (dbCategory.OdooId > 0)
            {
                var authenticated = await _odooService.AuthenticateAsync();
                if (!authenticated)
                    return false;

                var odooDeleted = await _odooService.DeleteRecordAsync("product.category", dbCategory.OdooId ?? 0);
                if (!odooDeleted)
                    return false;
            }
            //var dbDeleted = await _repository.DeleteAsync(id);
            //if (!dbDeleted)
            //    return false;

            return true;
        }



        public async Task<bool> DeleteCategoryInOdooAndDBAsync(int id)
        {
            var dbCategory = await GetByIdAsync(id);
            if (dbCategory == null)
                return false;

            // Delete from Odoo if present
            if (dbCategory.OdooId > 0)
            {
                var authenticated = await _odooService.AuthenticateAsync();
                if (!authenticated)
                    return false;

                var odooDeleted = await _odooService.DeleteRecordAsync("product.category", dbCategory.OdooId ?? 0);
                if (!odooDeleted)
                    return false;
            }
            var dbDeleted = await _repository.DeleteAsync(id);
            if (!dbDeleted)
                return false;

            return true;
        }




        public async Task<List<CategoryDto>> GetAllFromOdooAsync()
        {
            var authenticated = await _odooService.AuthenticateAsync();
            if (!authenticated)
                throw new Exception("Authentication to Odoo failed");

            var result = await _odooService.CallMethodAsync("product.category", "search_read", new object[]
            {
                new object[] {},
                new string[] { "id", "name", "parent_id" }
            });

            var categoryList = new List<CategoryDto>();
            if (result.HasValue)
            {
                foreach (var item in result.Value.EnumerateArray())
                {
                    categoryList.Add(new CategoryDto
                    {
                        Name = item.GetProperty("name").GetString(),
                        UpperCategoryId = item.TryGetProperty("parent_id", out var parentId) && parentId.ValueKind == JsonValueKind.Number
                            ? parentId.GetInt32()
                            : 0,
                        OdooId = item.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.Number
                            ? id.GetInt32()
                            : 0
                    });
                }
            }

            return categoryList;
        }
    }
}

