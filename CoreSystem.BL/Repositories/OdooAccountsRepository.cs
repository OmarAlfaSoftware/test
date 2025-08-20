using AutoMapper;
using AutoMapper.QueryableExtensions;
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
    public class OdooAccountsRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OdooAccountsRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<OdooAccounts>> GetAllAsync()
        {
            return await _context.tOdooAccounts.Include(a => a.kMarketplaceType)
                //.Where(s => s.MarketplaceType.bEnabled == true)
                .ProjectTo<OdooAccounts>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<OdooAccounts?> GetByIdAsync(int id)
        {
            var entity = await _context.tOdooAccounts
                .Include(a => a.kMarketplaceType)
                .FirstOrDefaultAsync(a => a.Id == id);

            return entity == null ? null : _mapper.Map<OdooAccounts>(entity);
        }

        public async Task<int> AddAsync(OdooAccounts dto)
        {

            var entity = new tOdooAccount() { AccountName = dto.AccountName, DataBaseName = dto.DataBaseName, URL = dto.URL, kMarketplaceTypeId = dto.marketplaceTypeId };
            _context.tOdooAccounts.Add(entity);
            var AcceftedRows = await _context.SaveChangesAsync();
            return AcceftedRows > 0 ? entity.Id : 0; // Return the Id if successful, otherwise 0
        }

        public async Task<int> UpdateAsync(tOdooAccount dto)
        {
            var entity = await _context.tOdooAccounts.FindAsync(dto.Id);
            if (entity != null)
            {
                _mapper.Map(dto, entity);
                _context.tOdooAccounts.Update(entity);
                var AffectedRows = await _context.SaveChangesAsync();
                return AffectedRows > 0 ? entity.Id : 0; // Return the Id if successful, otherwise 0
            }
            return 0; // Return 0 if the entity was not found
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tOdooAccounts.FindAsync(id);
            if (entity != null)
            {
                _context.tOdooAccounts.Remove(entity);
                var AffectedRows = await _context.SaveChangesAsync();
                return AffectedRows > 0; // Return true if the entity was successfully deleted
            }
            return false; // Return false if the entity was not found
        }
    }
}
