using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ProductImageService
    {
        private readonly ProductImageRepository _repository;
        private readonly ProductImageMappingService _mappingService;
        private readonly OdooMiddlewareService _odooService;
        private readonly ProductRepository _productRepository;
        private readonly IMapper _mapper;
        public ProductImageService(ProductImageRepository repository,
                                   ProductImageMappingService mappingService,
                                   OdooMiddlewareService odooService,
                                   ProductRepository productRepository,
                                   IMapper mapper)
        {
            _repository = repository;
            _mappingService = mappingService;
            _odooService = odooService;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IQueryable<ProductImageDto>> GetAllAsync()
        {
            return  _repository.GetAllAsync();
        }

        public async Task<ProductImageDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ProductImageDto>(entity);
        }

        public async Task<int> CreateAndUploadAsync(ProductImageDto dto)
        {

            if (string.IsNullOrWhiteSpace(dto.Image))
                throw new ArgumentException("Image data is required");

            var base64 = dto.Image.Contains(",")
                ? dto.Image[(dto.Image.IndexOf(",") + 1)..]
                : dto.Image;

            dto.ImageBytes = Convert.FromBase64String(base64);

            var imageId = await _repository.InsertAsync(dto.Image, dto.ImageBytes, dto.Number);
            if (dto.ProductId > 0)
                await _mappingService.CreateAsync(new ProductImageMappingDto { ProductId = dto.ProductId ,ProductImageId = imageId , ProductImageMappingId = 0 });
            //var odooProductId = await _productRepository.GetOdooProductIdByLocalProductIdAsync(dto.ProductId);
            //if ( odooProductId > 0)
            //{
            //    var fields = new { image_1920 = base64 };
            //    var success = await _odooService.UpdateRecordAsync("product.product", odooProductId ?? 0, fields);
            //    if (!success)
            //        throw new Exception("Failed to update image in Odoo");
            //}

            return imageId;
        }

        public async Task<int> DeleteWithMappingAsync(int id)
        {
            await _mappingService.DeleteAsync(id);
            return await _repository.DeleteAsync(id);
        }

        public async Task<List<ProductImageDto>> GetByProductIdAsync(int productId)
        {
            var images = await _repository.GetByProductId(productId);
            return _mapper.Map<List<ProductImageDto>>(images);
        }

    }
}
