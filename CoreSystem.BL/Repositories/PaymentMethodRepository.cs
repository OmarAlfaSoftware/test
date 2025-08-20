using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class PaymentMethodRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public PaymentMethodRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Get all payment methods
        public IQueryable<PaymentMethodDTO> GetAllAsync()
        {
            return _context.tPaymentMethods
                .AsNoTracking()
                .OrderBy(p => p.kPaymentMethodId)
                .ProjectTo<PaymentMethodDTO>(_mapper.ConfigurationProvider);
        }

        // Get payment method by ID
        public async Task<tPaymentMethod?> GetByIdAsync(int id)
        {
            return await _context.tPaymentMethods
                .FirstOrDefaultAsync(p => p.kPaymentMethodId == id);
        }

        public async Task<int> InsertAsync(PaymentMethodDTO dto)
        {
            var entity = _mapper.Map<tPaymentMethod>(dto);
            _context.tPaymentMethods.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kPaymentMethodId;
        }

        // Update payment method
        public async Task<bool> UpdateAsync(PaymentMethodDTO dto)
        {
            var entity = await _context.tPaymentMethods
                .FirstOrDefaultAsync(p => p.kPaymentMethodId == dto.Id);

            if (entity == null) return false;

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // Delete payment method
        public async Task<bool> DeleteAsync(int id)
        {
            var method = await _context.tPaymentMethods
                .FirstOrDefaultAsync(p => p.kPaymentMethodId == id);

            if (method == null) return false;

            _context.tPaymentMethods.Remove(method);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}