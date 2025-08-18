using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class PaymentMethodService
    {
        private readonly PaymentMethodRepository _repository;
        private readonly IMapper _mapper;
        public PaymentMethodService(PaymentMethodRepository repository , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Get all payment methods
        public async Task<List<PaymentMethodDTO>> GetAllAsync()
        {
            var paymentMethods = _repository.GetAllAsync();
            return await paymentMethods.ToListAsync();
        }

        // Get a payment method by its ID
        public async Task<PaymentMethodDTO?> GetByIdAsync(int id)
        {
            var paymentMethod = await _repository.GetByIdAsync(id);
            return paymentMethod == null ? null : _mapper.Map<PaymentMethodDTO>(paymentMethod);
        }

        // Create a new payment method
        public async Task<int> CreateAsync(PaymentMethodDTO method)
        {
            return await _repository.InsertAsync(method);
        }

        // Update an existing payment method
        public async Task<bool> UpdateAsync(PaymentMethodDTO method)
        {
            return await _repository.UpdateAsync(method);
        }

        // Delete a payment method by ID
        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
