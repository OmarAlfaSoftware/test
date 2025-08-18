using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class AttributeGroupService
    {
        private readonly AttributeGroupRepository _repository;

        public AttributeGroupService(AttributeGroupRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<AttributeGroupDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<AttributeGroupDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(AttributeGroupDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task UpdateAsync(AttributeGroupDto dto)
        {
            await _repository.UpdateAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
