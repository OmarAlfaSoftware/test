using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ResponsiblePersonGPSRService
    {
        private readonly ResponsiblePersonGPSRRepository _repository;

        public ResponsiblePersonGPSRService(ResponsiblePersonGPSRRepository repository)
        {
            _repository = repository;
        }


        public async Task<List<ResponsiblePersonGPSRDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync().ToListAsync();
        }

        public async Task<ResponsiblePersonGPSRDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : entity;
        }

        public Task<int> CreateAsync(ResponsiblePersonGPSRDto dto)
        {
            return _repository.CreateAsync(dto);
        }

        public Task<int> UpdateAsync(ResponsiblePersonGPSRDto dto)
        {
            return _repository.UpdateAsync(dto);
        }

        public Task<int> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

    }

}
