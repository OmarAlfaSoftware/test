using CoreSystem.BL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class AttributeValueService
    {
        private readonly AttributeValueRepository _repository;

        public AttributeValueService(AttributeValueRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<AttributeValueDto> GetAll()
        {
            return _repository.GetAll();
        }

        public async Task<AttributeValueDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(AttributeValueDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task UpdateAsync(AttributeValueDto dto)
        {
            await _repository.UpdateAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
