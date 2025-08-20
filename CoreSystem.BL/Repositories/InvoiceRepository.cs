using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using CoreSystem.DAL.Context.Context;
    using CoreSystem.DAL.Context.Models;
    using CoreSystem.Shared.DTOs;
    using Microsoft.EntityFrameworkCore;

    public class InvoiceRepository 
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public InvoiceRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .Include(i => i.Order)
                .ToListAsync();
        }

        public async Task<Invoice> GetByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.Order)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task AddAsync(Invoice invoice)
        {
            await _context.Invoices.AddAsync(invoice);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
            await _context.SaveChangesAsync();
        }

        public async Task<InvoiceFileDto> GetByNumber(string invoiceNumber)
        {
            var data =  await _context.Invoices
                .Include(i => i.Order)
                .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
            return _mapper.Map<InvoiceFileDto>(data);
        }
        public async Task DeleteAsync(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice != null)
            {
                _context.Invoices.Remove(invoice);
                await _context.SaveChangesAsync();
            }
        }
    }

}
