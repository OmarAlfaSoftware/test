using CoreSystem.BL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class AttributeService
    {
        private readonly AttributeRepository _repository;

        public AttributeService(AttributeRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<AttributeDto> GetAll()
        {
            return _repository.GetAll();
        }

        public async Task<AttributeDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(AttributeDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task UpdateAsync(AttributeDto dto)
        {
            await _repository.UpdateAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
