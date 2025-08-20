using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class LanguageService
    {
        private readonly LanguageRepository _repository;

        public LanguageService(LanguageRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<LanguageDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<int> AddLanguageAsync(LanguageDto dto)
        {
            return await _repository.AddAsync(dto);
        }

        public async Task<int> UpdateLanguageAsync(LanguageDto dto)
        {
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> DeleteLanguageAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<LanguageDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
