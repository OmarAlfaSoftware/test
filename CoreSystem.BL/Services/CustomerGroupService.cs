using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class CustomerGroupService
    {
        private readonly CustomerGroupRepository _repository;

        public CustomerGroupService(CustomerGroupRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<CustomerGroupDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<int> AddGroupAsync(CustomerGroupDto dto)
        {
           return await _repository.AddAsync(dto);
        }

        public async Task<int> UpdateGroupAsync(CustomerGroupDto dto)
        {
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> DeleteGroupAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<CustomerGroupDto?> GetById(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
