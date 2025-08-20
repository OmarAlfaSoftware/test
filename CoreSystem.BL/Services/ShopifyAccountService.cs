using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ShopifyAccountService
    {
        private readonly ShopifyAccountRepository _repository;

        public ShopifyAccountService(ShopifyAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ShopifyAccountDTO>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<ShopifyAccountDTO?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<int> AddAsync(ShopifyAccountDTO account) => await _repository.AddAsync(account);

        public async Task<int> UpdateAsync(ShopifyAccountDTO account) => await _repository.UpdateAsync(account);

        public async Task<bool> DeleteAsync(int id) => await _repository.DeleteAsync(id);
    }
}
