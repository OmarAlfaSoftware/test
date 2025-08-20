using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class PaginationHelper
    {
        public readonly IMapper _mapper;
        public PaginationHelper(IMapper mapper)
        {
            _mapper = mapper;
        }
        public async Task<PaginatedDtoResult<TDto>> GetPaginatedDtoAsync<TEntity, TDto>(
            IQueryable<TEntity> query,
            IMapper mapper,
            int page = 1,
            int pageSize = 10,
            Expression<Func<TEntity, bool>> filter = null,
            Expression<Func<TEntity, object>> orderBy = null,
            bool descending = false)
            where TEntity : class
        {
            // Total items in the full table (without filter)
            var totalAllCount = await query.CountAsync();

            // Apply filter
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // Total count after filtering
            var totalCount = await query.CountAsync();

            // Apply sorting if provided
            if (orderBy != null)
            {
                query = descending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);
            }

            // Important: defer projection until after pagination
            var pagedQuery = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            // Now project to DTO
            var items = await pagedQuery
                .ProjectTo<TDto>(mapper.ConfigurationProvider)
                .ToListAsync();

            //var itemsList = await pagedQuery.ToListAsync();

            //// Perform the mapping client-side using AutoMapper
            //var items = _mapper.Map<List<TDto>>(itemsList);
            return new PaginatedDtoResult<TDto>
            {
                TotalCount = totalCount,
                TotalItems = totalAllCount,
                PageSize = pageSize,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = items
            };
        }



    }
}
