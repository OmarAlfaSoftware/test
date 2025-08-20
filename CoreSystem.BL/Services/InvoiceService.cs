using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    using AutoMapper;
    using CoreSystem.BL.Repositories;
    using CoreSystem.DAL.Context.Models;
    using CoreSystem.Shared.DTOs;

    public class InvoiceService 
    {
        private readonly InvoiceRepository _repository;
        private readonly IMapper _mapper;

        public InvoiceService(InvoiceRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceFileDto>> GetAllAsync()
        {
            var invoices = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<InvoiceFileDto>>(invoices);
        }

        public async Task<InvoiceFileDto> GetByIdAsync(int id)
        {
            var invoice = await _repository.GetByIdAsync(id);
            return _mapper.Map<InvoiceFileDto>(invoice);
        }

        public async Task<InvoiceFileDto> CreateAsync(InvoiceFileDto invoiceDto)
        {
            var invoice = _mapper.Map<Invoice>(invoiceDto);
            invoice.CreatedAt = DateTimeOffset.UtcNow;

            await _repository.AddAsync(invoice);
            return _mapper.Map<InvoiceFileDto>(invoice);
        }

        public async Task<InvoiceFileDto> UpdateAsync(InvoiceFileDto invoiceDto)
        {
            var invoice = await _repository.GetByIdAsync(invoiceDto.Id);
            if (invoice == null) return null;

            _mapper.Map(invoiceDto, invoice);

            await _repository.UpdateAsync(invoice);
            return _mapper.Map<InvoiceFileDto>(invoice);
        }

        public async Task<InvoiceFileDto> GetByNumber(string OrderNumber)
        {
            return await _repository.GetByNumber(OrderNumber);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }

}
