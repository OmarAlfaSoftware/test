using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs.Marketplace;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class OttoAccountService
    {
        private readonly OttoAccountRepository _repository;

        public OttoAccountService(OttoAccountRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<OttoAccountDto> GetAllAccountsAsync()
        {
            return  _repository.GetAllAsync();
        }

        public async Task AddAccountAsync(OttoAccountDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task UpdateAccountAsync(OttoAccountDto dto)
        {
            await _repository.UpdateAsync(dto);
        }

        public async Task DeleteAccountAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

       

        public OttoAccountDto? GetByIdAsync(int id)
        {
            return _repository.GetAllAsync().FirstOrDefault(s => s.Id == id);
        }
    }
}
