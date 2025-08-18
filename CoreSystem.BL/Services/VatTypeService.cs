using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class VatTypeService
    {
        private readonly VatTypeRepository _repository;
        private readonly IMapper _mapper;

        public VatTypeService(VatTypeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<VatTypeDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync().ToListAsync();
        }

        public async Task<VatTypeDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<VatTypeDto>(entity);
        }

        public async Task<int> CreateAsync(VatTypeDto dto)
        {
            var entity = _mapper.Map<tVatType>(dto);
            return await _repository.CreateAsync(entity);
        }

        //public async Task<int> UpdateAsync(VatTypeDto dto)
        //{
        //    return await _repository.UpdateAsync(dto);
        //}

        public async Task<int> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

    }
}
