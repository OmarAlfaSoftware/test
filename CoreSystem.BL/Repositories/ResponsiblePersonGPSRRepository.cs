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
    public class ResponsiblePersonGPSRRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ResponsiblePersonGPSRRepository(AppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ResponsiblePersonGPSRDto> GetAllAsync()
        {
            return _context.tResponsiblePersonGPSRs.AsNoTracking().ProjectTo<ResponsiblePersonGPSRDto>(_mapper.ConfigurationProvider);
        }

        public async Task<ResponsiblePersonGPSRDto?> GetByIdAsync(int id)
        {
            var entity = await _context.tResponsiblePersonGPSRs.FindAsync(id);
            return entity == null ? null : _mapper.Map<ResponsiblePersonGPSRDto>(entity);
        }

        public async Task<int> CreateAsync(ResponsiblePersonGPSRDto entity)
        {
            var newEntity = _mapper.Map<tResponsiblePersonGPSR>(entity);
            await _context.tResponsiblePersonGPSRs.AddAsync(newEntity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? newEntity.kResponsiblePersonGPSRId : 0;
        }

        public async Task<int> UpdateAsync(ResponsiblePersonGPSRDto entity)
        {
            var existingEntity = await _context.tResponsiblePersonGPSRs.FindAsync(entity.ResponsiblePersonGPSRId);
            if (existingEntity == null) return 0;
            _mapper.Map(entity, existingEntity); // updates existing object
            _context.tResponsiblePersonGPSRs.Update(existingEntity);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _context.tResponsiblePersonGPSRs.FindAsync(id);
            if (entity == null) return 0;
            _context.tResponsiblePersonGPSRs.Remove(entity);
            return await _context.SaveChangesAsync();
        }
    }
}