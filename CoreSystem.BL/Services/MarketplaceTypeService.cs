using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class MarketplaceTypeService
    {
        private readonly MarketplaceTypeRepository _repository;

        public MarketplaceTypeService(MarketplaceTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MarketplaceTypeDTO>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<object> GetAccountsByMarketplaceTypeIdAsync(int id) => await _repository.GetAccountsByMarketplaceTypeIdAsync(id);
        public async Task<object> GetAccountByMarketplaceTypeIdAndAccountIdAsync(int MarketplaceAccount, int AccountId) => await _repository.GetAccountByMarketplaceTypeIdAndAccountIdAsync(MarketplaceAccount, AccountId);
        public async Task<MarketplaceTypeDTO?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<MarketplaceTypeDTO?> GetByName(string marketplaceName) => await _repository.GetByName(marketplaceName);
        public async Task<int> AddAsync(MarketplaceTypeDTO dto) => await _repository.AddAsync(dto);

        public async Task<int> CreateAccount(ExpandoObject data) => await _repository.CreateAccount(data);

        public async Task<bool> UpdateAccount(ExpandoObject data) => await _repository.UpdateAccount(data);

        public async Task<bool> DeleteAccount(int marketplaceTypeId, int accountId) => await _repository.DeleteAccount(marketplaceTypeId, accountId);

        public async Task<int> UpdateAsync(MarketplaceTypeDTO dto) => await _repository.UpdateAsync(dto);

        public async Task<bool> DeleteAsync(int id) => await _repository.DeleteAsync(id);

        public async Task<bool> UpdateEnabledAsync(List<MarketplaceTypeDTO> selections) => await _repository.UpdateEnabledAsync(selections);

        public async Task<List<MarketplaceTypeDTO>> GetAllEnabledAsync() => await _repository.GetAllEnabledAsync();
        public async Task<List<MarketplaceAccountSelectItem>> GetMarketplaceAccountSelectListAsync() => await _repository.GetMarketplaceAccountSelectListAsync();
        public async Task<bool> ToggleSyncStatusAsync(ToggleSyncStatusDTO dto) => await _repository.ToggleSyncStatusAsync(dto);


    }
}
