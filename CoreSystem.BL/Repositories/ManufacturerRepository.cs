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
    public class ManufacturerRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ManufacturerRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        } 

        public IQueryable<ManufacturerDto> GetAllAsync()
        {
            return _context.tManufacturers
                .AsNoTracking()
                .ProjectTo<ManufacturerDto>(_mapper.ConfigurationProvider)
                .AsSplitQuery();
        }

        public async Task<ManufacturerDto?> GetByIdAsync(int id)
        {
            var entity = await _context.tManufacturers.FindAsync(id);
            return entity != null ? _mapper.Map<ManufacturerDto>(entity) : null;
        }

        public async Task<int> AddAsync(ManufacturerDto dto)
        {
            var entity = _mapper.Map<tManufacturer>(dto);
            _context.tManufacturers.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kManufacturerId;
        }

        public async Task<int> UpdateAsync(ManufacturerDto dto)
        {
            var entity = await _context.tManufacturers.FindAsync(dto.ManufacturerId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);

            _context.tManufacturers.Update(entity);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0 ? entity.kManufacturerId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tManufacturers.FindAsync(id);
            if (entity != null)
            {
                _context.tManufacturers.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
