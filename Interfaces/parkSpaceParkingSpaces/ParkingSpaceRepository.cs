using CarParkSpace.Data;
using CarParkSpace.Models;
using Microsoft.EntityFrameworkCore;

namespace CarParkSpace.Interfaces.parkSpaceParkingSpaces
{
    public class ParkingSpaceRepository: IParkingSpaceRepository
    {
        private readonly ApplicationDbContext _context;
        public ParkingSpaceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ParkingSpace parkingSpace)
        {
            await _context.ParkingSpaces.AddAsync(parkingSpace);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var space = await _context.ParkingSpaces.FindAsync(id);
            if (space != null)
            {
                _context.ParkingSpaces.Remove(space);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ParkingSpace>> GetAllAsync()
        {
            return await  _context.ParkingSpaces.ToListAsync();
        }

        public async Task<ParkingSpace?> GetByIdAsync(int id)
        {
          return await _context.ParkingSpaces.Include(ps => ps.Images).FirstOrDefaultAsync(ps => ps.ParkingSpaceId == id);
        }

        public async Task<IEnumerable<ParkingSpace>> GetByOwnerAsync(int ownerId)
        {
            return await _context.ParkingSpaces.Where(ps => ps.OwnerId == ownerId).ToListAsync();
        }

        public async Task<IEnumerable<ParkingSpace>> SearchAsync(string city, int carSizeId, decimal maxPrice, bool isAvailable)
        {
            return await _context.ParkingSpaces
                .Where(p => p.City == city && p.SupportedCarSizeId == carSizeId &&
                p.PricePerMonth <= maxPrice && p.IsAvailable == isAvailable)
                .ToListAsync();
        }

        public async Task UpdateAsync(ParkingSpace parkingSpace)
        {
            _context.ParkingSpaces.Update(parkingSpace);
            await _context.SaveChangesAsync();

        }
    }
}
