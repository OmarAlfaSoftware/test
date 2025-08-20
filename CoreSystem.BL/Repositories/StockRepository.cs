using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class StockRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StockRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ProductStockDTO> GetAllWithProductAsync()
        {
            return _context.tProductStocks
                .Include(p => p.kProductVariant)
                .AsNoTracking()
                .ProjectTo<ProductStockDTO>(_mapper.ConfigurationProvider)
                .AsSplitQuery();

        }


        public async Task<tProductStock?> GetByIdAsync(int id)
        {
            return await _context.tProductStocks
                .Include(p => p.kProductVariant)
                .FirstOrDefaultAsync(p => p.kProductStockId == id);
        }


        public async Task<int> CreateAsync(tProductStock stock)
        {
            _context.tProductStocks.Add(stock);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(tProductStock stock)
        {
            var existing = await _context.tProductStocks.FindAsync(stock.kProductStockId);
            if (existing == null) return 0;

            _mapper.Map(stock, existing);

            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var stock = await _context.tProductStocks.FindAsync(id);
            if (stock == null) return 0;

            _context.tProductStocks.Remove(stock);
            return await _context.SaveChangesAsync();
        }
    }
}