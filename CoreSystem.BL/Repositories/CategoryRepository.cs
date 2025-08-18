using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Services;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class CategoryRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CategoryRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<CategoryDto> GetAll()
        {
            //return _context.tProductCategories
            //    .AsNoTracking()
            //    .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            //    .AsSplitQuery();
            return _context.tProductCategories
                .AsNoTracking()
                .Join(
                    _context.tProductCategories, // Self join on the same table
                    category => category.kUpperCategoryId, // Join condition (self-reference)
                    upperCategory => upperCategory.kProductCategoryId, // Join condition (referencing the parent category)
                    (category, upperCategory) => new { category, upperCategory } // Combine both categories
                )
                .Select(x => new CategoryDto
                {
                    ProductCategoryId = x.category.kProductCategoryId, // Access ProductCategoryId of the current category
                    Name = x.category.sName, // Category Name
                    UpperCategoryId = x.category.kUpperCategoryId, // Parent category ID
                    OdooId = x.category.kOdooReference, // Odoo Reference ID
                    UpperCategoryName = x.upperCategory.sName // Parent category name (from self-join)
                })
                .AsSplitQuery();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            //return await _context.tProductCategories
            //    .Where(c => c.kProductCategoryId == id)
            //    .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            //    .FirstOrDefaultAsync();
            return await _context.tProductCategories
                .Where(c => c.kProductCategoryId == id)
                .Join(
                    _context.tProductCategories, // Self join with the same table
                    category => category.kUpperCategoryId, // Key to join on (current category's upper category)
                    upperCategory => upperCategory.kProductCategoryId, // Key to join on (parent category)
                    (category, upperCategory) => new { category, upperCategory } // Create anonymous object combining both categories
                )
                .Select(x => new CategoryDto
                {
                    ProductCategoryId = x.category.kProductCategoryId, // Get the current category's ID
                    Name = x.category.sName, // Get the current category's name
                    UpperCategoryId = x.category.kUpperCategoryId, // Get the parent category's ID
                    OdooId = x.category.kOdooReference, // Get the current category's Odoo reference
                    UpperCategoryName = x.upperCategory.sName // Get the upper category's name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CategoryDto?> GetByNameAsync(string name)
        {
            return await _context.tProductCategories
                .Where(c => c.sName == name)
                .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<CategoryDto?> GetByNameAndParentIdAsync(string name, int parentId)
        {
            return await _context.tProductCategories
                .Where(c => c.sName == name && c.kUpperCategoryId == parentId)
                .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }
        //public async Task<PaginatedDtoResult<CategoryDto>> Search(int page, int pagesize, string? searchterm, string OrderBy)
        //{
        //    Expression<Func<tProductCategory, bool>> filter =
        //        string.IsNullOrWhiteSpace(searchterm) ? null : p => p.sName.ToLower().Contains(searchterm.ToLower());

        //    // Manual mapping for orderBy string
        //    Expression<Func<tProductCategory, object>> orderByExpression = OrderBy?.ToLower() switch
        //    {
        //        "name" => p => p.sName,
        //        "id" => p => p.kProductCategoryId,
        //        _ => null
        //    };

        //    var result = await new PaginationHelper(_mapper).GetPaginatedDtoAsync<tProductCategory, CategoryDto>(
        //        _context.tProductCategories.AsQueryable(),
        //        _mapper,
        //        page: page,
        //        pageSize: pagesize,
        //        filter: filter,
        //        orderBy: orderByExpression,
        //        descending: true
        //    );

        //    return result;
        //}

        public async Task<PaginatedDtoResult<CategoryDto>> Search(int page, int pagesize, string? searchterm, string OrderBy)
        {
            var baseQuery = _context.tProductCategories
                .AsNoTracking()
                .Select(cat => new
                {
                    cat,
                    upper = _context.tProductCategories
                                .Where(u => u.kProductCategoryId == cat.kUpperCategoryId)
                                .Select(u => u.sName)
                                .FirstOrDefault()
                });

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(searchterm))
            {
                var loweredTerm = searchterm.ToLower();
                baseQuery = baseQuery.Where(x => x.cat.sName.ToLower().Contains(loweredTerm));
            }

            // Apply sorting
            baseQuery = OrderBy?.ToLower() switch
            {
                "name" => baseQuery.OrderBy(x => x.cat.sName),
                "id" => baseQuery.OrderBy(x => x.cat.kProductCategoryId),
                _ => baseQuery.OrderBy(x => x.cat.kProductCategoryId)
            };

            // Get total count before paging
            var totalCount = await baseQuery.CountAsync();

            // Apply paging
            var result = await baseQuery
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .Select(x => new CategoryDto
                {
                    ProductCategoryId = x.cat.kProductCategoryId,
                    Name = x.cat.sName,
                    UpperCategoryId = x.cat.kUpperCategoryId,
                    OdooId = x.cat.kOdooReference,
                    UpperCategoryName = x.upper // already fetched as string
                })
                .ToListAsync();

            return new PaginatedDtoResult<CategoryDto>
            {
                Items = result,
                TotalCount = totalCount
            };
        }




        public async Task<List<CategoryDto>> GetCategoriesBySearchTermAsync(string searchTerm)
        {
            var categories = await _context.tProductCategories
                .Where(c => c.sName.ToLower().Contains(searchTerm.ToLower())) 
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<int?> GetCategoryIdByOdooReferenceAsync(int odooId)
        {
            return await _context.tProductCategories
                .Where(c => c.kOdooReference == odooId)
                .Select(c => (int?)c.kProductCategoryId)
                .FirstOrDefaultAsync();
        }

        public async Task<HashSet<int>> GetAllOdooCategoryIdsAsync()
        {
            return await _context.tProductCategories
                .Where(c => c.kOdooReference.HasValue)
                .Select(c => c.kOdooReference.Value)
                .ToHashSetAsync();
        }

        public async Task<int> AddAsync(CategoryDto dto)
        {
            var entity = _mapper.Map<tProductCategory>(dto);
            _context.tProductCategories.Add(entity);
            try
            {
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0 ? entity.kProductCategoryId : 0;
            }
            catch (DbUpdateException dbEx)
            {
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                throw new Exception($"Database update failed: {innerMessage}", dbEx);
            }
        }

        public async Task<int> UpdateAsync(CategoryDto dto)
        {
            var entity = await _context.tProductCategories.FindAsync(dto.ProductCategoryId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);
            _context.tProductCategories.Update(entity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kProductCategoryId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tProductCategories.FindAsync(id);
            if (entity != null)
            {
                _context.tProductCategories.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
