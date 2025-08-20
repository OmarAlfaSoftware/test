using CoreSystem.BL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class MarketplaceConfigurationService
    {
        private readonly MarketplaceConfigurationRepository _repository;

        public MarketplaceConfigurationService(MarketplaceConfigurationRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<MarketplaceConfigurationDto> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public async Task AddAsync(MarketplaceConfigurationDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task UpdateAsync(MarketplaceConfigurationDto dto)
        {
            await _repository.UpdateAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
