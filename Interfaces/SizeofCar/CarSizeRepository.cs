using CarParkSpace.Data;
using CarParkSpace.Models;
using Microsoft.EntityFrameworkCore;

namespace CarParkSpace.Interfaces.SizeofCar
{
    public class CarSizeRepository : ICarSizeRepository
    {
        private readonly ApplicationDbContext _context;

        public CarSizeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CarSize?> GetByIdAsync(int id) =>
            await _context.CarSizes.FindAsync(id);

        public async Task<IEnumerable<CarSize>> GetAllAsync() =>
            await _context.CarSizes.ToListAsync();

        public async Task AddAsync(CarSize carSize)
        {
            _context.CarSizes.Add(carSize);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CarSize carSize)
        {
            _context.CarSizes.Update(carSize);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var carSize = await _context.CarSizes.FindAsync(id);
            if (carSize != null)
            {
                _context.CarSizes.Remove(carSize);
                await _context.SaveChangesAsync();
            }
        }
    }

}
