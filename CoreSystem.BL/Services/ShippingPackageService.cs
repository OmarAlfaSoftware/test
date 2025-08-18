using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ShippingPackageService
    {
        private readonly ShippingPackageRepository _repository;
        private readonly IMapper _mapper;
        public ShippingPackageService(ShippingPackageRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ShippingPackageDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync().ToListAsync();
        }

        public async Task<ShippingPackageDTO?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ShippingPackageDTO>(entity);
        }

        public Task<int> CreateAsync(ShippingPackageDTO dto)
        {
            var entity = _mapper.Map<tShippingPackage>(dto);
            return _repository.CreateAsync(entity);
        }

        public Task<int> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }


    }

}
