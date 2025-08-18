using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class KauflandAccountService
    {
        private readonly KauflandAccountRepository _repository;

        public KauflandAccountService(KauflandAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<KauflandAccountDTO>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<KauflandAccountDTO?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<int> AddAsync(KauflandAccountDTO dto) => await _repository.AddAsync(dto);

        public async Task<int> UpdateAsync(KauflandAccountDTO dto) => await _repository.UpdateAsync(dto);

        public async Task<bool> DeleteAsync(int id) => await _repository.DeleteAsync(id);
    }
}
