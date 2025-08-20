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
    public class AttributeRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public AttributeRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<AttributeDto> GetAll()
        {
            return _context.tAttributes
                .AsNoTracking()
                .ProjectTo<AttributeDto>(_mapper.ConfigurationProvider);
        }

        public async Task<AttributeDto?> GetByIdAsync(int id)
        {
            return await _context.tAttributes
                .Where(a => a.kAttributeId == id)
                .ProjectTo<AttributeDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(AttributeDto dto)
        {
            var entity = _mapper.Map<tAttribute>(dto);
            _context.tAttributes.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kAttributeId;
        }

        public async Task<int> GetOrCreateAttributeAsync(string name)
        {
            var attr = await _context.Set<tAttribute>()
                               .FirstOrDefaultAsync(a => a.sName == name);

            if (attr is null)
            {
                attr = new tAttribute { sName = name };
                _context.Add(attr);
                await _context.SaveChangesAsync();
            }

            return attr.kAttributeId;
        }


        public async Task<int> GetOrCreateValueAsync(int attrId, string value)
        {
            var attrVal = await _context.Set<tAttributeValue>()
                                  .FirstOrDefaultAsync(v => v.kAttribueId == attrId && v.sValue == value);

            if (attrVal is null)
            {
                attrVal = new tAttributeValue { kAttribueId = attrId, sValue = value };
                _context.Add(attrVal);
                await _context.SaveChangesAsync();
            }
            return attrVal.kAttributeValueId;
        }


        public async Task LinkVariantAttributeAsync(int variantId, int valueId)
        {
            bool exists = await _context.Set<tVariant_Attribute>()
                                  .AnyAsync(l => l.id == variantId &&
                                                 l.AttributeValueId == valueId);
            if (!exists)
            {
                _context.Add(new tVariant_Attribute
                {
                    variant_id = variantId,
                    AttributeValueId = valueId
                    
                });
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> UpdateAsync(AttributeDto dto)
        {
            var entity = await _context.tAttributes.FindAsync(dto.AttributeId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity); // Map changes
            _context.tAttributes.Update(entity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kAttributeId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tAttributes.FindAsync(id);
            if (entity != null)
            {
                _context.tAttributes.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
