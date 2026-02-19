using CarParkSpace.Data;
using CarParkSpace.DTOs.VehicleDTOs;
using Microsoft.EntityFrameworkCore;

namespace CarParkSpace.Interfaces.ParkSpaceViewRepo
{
    public class ParkingSpaceViewRepository : IParkingSpaceViewRepository
    {
        private readonly ApplicationDbContext _context;

        public ParkingSpaceViewRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(ParkingSpaceView view)
        {
            view.ViewDate = DateTime.UtcNow;
            await _context.AddAsync(view);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var view = await _context.Set<ParkingSpaceView>().FindAsync(id);
            if (view != null)
            {
                _context.Set<ParkingSpaceView>().Remove(view);
                await _context.SaveChangesAsync();
            }
            // Ensure all code paths return a Task by making the method async and awaiting as needed.
        }

        public async Task<IEnumerable<ParkingSpaceView>> GetAllAsync()
        {
            return await _context.Set<ParkingSpaceView>().ToListAsync();
        }

        public async Task<ParkingSpaceView?> GetByIdAsync(int id)
        {
            return await _context.Set<ParkingSpaceView>().
           FirstOrDefaultAsync(x => x.ViewId == id);
        }

        public Task<IEnumerable<ParkingSpaceView>> GetBySpaceAsync(int parkingSpaceId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ParkingSpaceView>> GetByUserAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(ParkingSpaceView view)
        {
            throw new NotImplementedException();
        }
    }
}
