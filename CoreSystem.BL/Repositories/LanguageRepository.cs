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
    public class LanguageRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public LanguageRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<LanguageDto> GetAllAsync()
        {
            return _context.tLanguages
                .AsNoTracking()
                .ProjectTo<LanguageDto>(_mapper.ConfigurationProvider)
                .AsSplitQuery();
        }

        public async Task<int> AddAsync(LanguageDto dto)
        {
            var entity = _mapper.Map<tLanguage>(dto);
            _context.tLanguages.Add(entity);
            await _context.SaveChangesAsync();

            return entity.kLanguageId;
        }

        public async Task<LanguageDto?> GetByIdAsync(int id)
        {
            return await _context.tLanguages
                .AsNoTracking()
                .Where(l => l.kLanguageId == id)
                .ProjectTo<LanguageDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> UpdateAsync(LanguageDto dto)
        {
            var entity = await _context.tLanguages.FindAsync(dto.LanguageId);
            if (entity == null) return 0;

            entity.sName = dto.Name;
            entity.sIsoCode = dto.IsoCode;

            _context.tLanguages.Update(entity);
            var affectedrows =  await _context.SaveChangesAsync();
            return affectedrows > 0 ? entity.kLanguageId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tLanguages.FindAsync(id);
            if (entity != null)
            {
                _context.tLanguages.Remove(entity);
                var affectedRows = await _context.SaveChangesAsync();
                return affectedRows > 0;
            }
            return false;
        }
    }
}
