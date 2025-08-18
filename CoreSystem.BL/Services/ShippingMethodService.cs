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
    public class ShippingMethodService
    {
        private readonly ShippingMethodRepository _repository;
        private readonly IMapper _mapper;
        public ShippingMethodService(ShippingMethodRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ShippingMethodDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync().ToListAsync();
        }

        public async Task<ShippingMethodDTO?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ShippingMethodDTO>(entity);
        }

        public Task<int> CreateAsync(ShippingMethodDTO dto)
        {
            var entity = _mapper.Map<tShippingMethod>(dto);
            return _repository.CreateAsync(entity);
        }

        public Task<int> UpdateAsync(ShippingMethodDTO dto)
        {
            var entity = _mapper.Map<tShippingMethod>(dto);
            return _repository.UpdateAsync(entity);
        }

        public Task<int> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

        // ---------------- Mapping Methods ----------------

        private ShippingMethodDTO MapToDto(tShippingMethod entity)
        {
            return new ShippingMethodDTO
            {
                Id = entity.kShippingMethodId,
                Name = entity.sName,
                Price = entity.dPrice ?? 0.00
            };
        }

        private tShippingMethod MapToEntity(ShippingMethodDTO dto)
        {
            return new tShippingMethod
            {
                kShippingMethodId = dto.Id,
                sName = dto.Name,
                dPrice = dto.Price
            };
        }
    }

    }
