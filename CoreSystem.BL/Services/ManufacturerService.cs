using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ManufacturerService
    {
        private readonly ManufacturerRepository _repository;

        public ManufacturerService(ManufacturerRepository repository)
        {
            _repository = repository;
        }

        // Get all manufacturers
        public IQueryable<ManufacturerDto> GetAllManufacturers()
        {
            return _repository.GetAllAsync();
        }

        // Get manufacturer by ID
        public async Task<ManufacturerDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // Add new manufacturer
        public async Task<int> AddManufacturerAsync(ManufacturerDto dto)
        {
            var result = await _repository.AddAsync(dto);
            return result;
        }

        // Update existing manufacturer
        public async Task<int> UpdateManufacturerAsync(ManufacturerDto dto)
        {
            var existing = await GetByIdAsync(dto.ManufacturerId);
            if (existing == null)
                return 0;

            var rowAffected = await _repository.UpdateAsync(dto);
            return rowAffected;
        }

        // Delete manufacturer
        public async Task<bool> DeleteManufacturerAsync(int id)
        {
            var existing = await GetByIdAsync(id);
            if (existing == null)
                return false;

            var rowAffected = await _repository.DeleteAsync(id);
            return rowAffected;
        }
    }
}
