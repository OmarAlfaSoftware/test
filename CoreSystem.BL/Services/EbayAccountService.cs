using CoreSystem.BL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class EbayAccountService
    {
        private readonly EbayAccountRepository _repository;

        public EbayAccountService(EbayAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EbayAccountDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task AddAsync(EbayAccountDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task UpdateAsync(EbayAccountDto dto)
        {
            await _repository.UpdateAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<EbayAccountDto?> GetByMarketplaceConfigIdAsync(int configId)
        {
            return await _repository.GetByMarketplaceConfigIdAsync(configId);
        }
    }
}
