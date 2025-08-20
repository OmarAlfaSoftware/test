using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class KauflandAccountRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public KauflandAccountRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<KauflandAccountDTO>> GetAllAsync()
        {
            return await _context.tKauflandAccounts
                .Include(a => a.MarketPlaceType)
                //.Where(s => s.MarketPlaceType.bEnabled == true)
                .ProjectTo<KauflandAccountDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<KauflandAccountDTO?> GetByIdAsync(int id)
        {
            var entity = await _context.tKauflandAccounts
                .Include(a => a.MarketPlaceType)
                .FirstOrDefaultAsync(a => a.Id == id);

            return entity == null ? null : _mapper.Map<KauflandAccountDTO>(entity);
        }

        public async Task<int> AddAsync(KauflandAccountDTO dto)
        {
            var entity = _mapper.Map<tKauflandAccount>(dto);
            entity.CreatedAt = DateTime.UtcNow; // Set CreatedAt to current UTC time
            _context.tKauflandAccounts.Add(entity);
            var result = await _context.SaveChangesAsync();
            return result > 0 ? entity.Id : 0;
        }

        public async Task<int> UpdateAsync(KauflandAccountDTO dto)
        {
            var entity = await _context.tKauflandAccounts.FindAsync(dto.Id);
            if (entity != null)
            {
                _mapper.Map(dto, entity);
                _context.tKauflandAccounts.Update(entity);
                var result = await _context.SaveChangesAsync();
                return result > 0 ? entity.Id : 0;
            }
            return 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tKauflandAccounts.FindAsync(id);
            if (entity != null)
            {
                _context.tKauflandAccounts.Remove(entity);
                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }
    }
}
