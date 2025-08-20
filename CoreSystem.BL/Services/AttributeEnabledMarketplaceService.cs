using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class AttributeEnabledMarketplaceService
    {
        private readonly AttributeEnabledMarketplaceRepository _repository;

        public AttributeEnabledMarketplaceService(AttributeEnabledMarketplaceRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<AttributeEnabledMarketplaceDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task AddAsync(AttributeEnabledMarketplaceDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
