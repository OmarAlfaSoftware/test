using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;


namespace CoreSystem.BL.Repositories
{
    public class OrderPositionRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public OrderPositionRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Get all order positions
        public IQueryable<OrderPositionDTO> GetAllAsync()
        {
            return _context.tOrderPositions
                .AsNoTracking()
                .ProjectTo<OrderPositionDTO>(_mapper.ConfigurationProvider);
        }

        // Get order positions by order ID
        public async Task<IQueryable<OrderPositionDTO>> GetByOrderIdAsync(int orderId)
        {
            return _context.tOrderPositions
                .AsNoTracking()
                .Where(op => op.kOrderId == orderId)
                .Include(op => op.kVariant)
                .ProjectTo<OrderPositionDTO>(_mapper.ConfigurationProvider);
        }

        // Insert a new order position
        public async Task<int> InsertAsync(tOrderPosition orderPosition)
        {
            _context.tOrderPositions.Add(orderPosition);
            await _context.SaveChangesAsync();
            return orderPosition.kOrderPositionId;
        }

        // Update an existing order position
        public async Task<bool> UpdateAsync(tOrderPosition orderPosition)
        {
            var existingOrderPosition = await _context.tOrderPositions
                .FirstOrDefaultAsync(op => op.kOrderPositionId == orderPosition.kOrderPositionId);

            if (existingOrderPosition == null) return false;

            _context.tOrderPositions.Update(orderPosition);

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task DeleteOrderPositionByOrderId(int orderId)
        {
            var positionsToDelete = await _context.tOrderPositions
                .Where(op => op.kOrderId == orderId)
                .ToListAsync();

            if (positionsToDelete.Any())
            {
                _context.tOrderPositions.RemoveRange(positionsToDelete);
                await _context.SaveChangesAsync();
            }
        }
        // Delete an order position
        public async Task<bool> DeleteAsync(int orderPositionId)
        {
            var orderPosition = await _context.tOrderPositions
                .FirstOrDefaultAsync(op => op.kOrderPositionId == orderPositionId);

            if (orderPosition == null) return false;

            _context.tOrderPositions.Remove(orderPosition);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}