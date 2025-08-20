using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class ProductImageRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductImageRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ProductImageDto> GetAllAsync()
        {
            return _context.tProductImages
                .AsNoTracking()
                .ProjectTo<ProductImageDto>(_mapper.ConfigurationProvider);
        }

        public async Task<tProductImage?> GetByIdAsync(int id)
        {
            return await _context.tProductImages.FindAsync(id);
        }

        public async Task<int> InsertAsync(string base64ImageData, byte[] fileBytes, int number)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // Default to .jpg
            string extension = ".jpg";

            // Try extract extension from base64 header
            if (base64ImageData.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var start = base64ImageData.IndexOf('/') + 1;
                    var end = base64ImageData.IndexOf(';');
                    var ext = base64ImageData.Substring(start, end - start);
                    extension = "." + ext;
                }
                catch
                {
                    extension = ".jpg";
                }
            }

            // Save image file
            string uniqueFileName = Guid.NewGuid() + extension;
            string filePath = Path.Combine(folderPath, uniqueFileName);
            await File.WriteAllBytesAsync(filePath, fileBytes);

            string relativePath = Path.Combine("Images", uniqueFileName);

            // Create EF entity
            var entity = new tProductImage
            {
                sImage = relativePath,
                iNumber = number
            };

            _context.tProductImages.Add(entity);
            await _context.SaveChangesAsync();

            return entity.kProductImageId;
        }
        public async Task<int> UpdateAsync(tProductImage entity)
        {
            _context.tProductImages.Update(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<tProductImage>> GetByProductId(int productId)
        {
            return await _context.tProductImageMappings
                .Where(m => m.kProductId == productId)
                .Join(_context.tProductImages,
                      mapping => mapping.kProductImageId,
                      image => image.kProductImageId,
                      (mapping, image) => image)
                .ToListAsync();
        }


        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _context.tProductImages.FindAsync(id);
            if (entity == null) return 0;
            _context.tProductImages.Remove(entity);
            return await _context.SaveChangesAsync();
        }
    }

}