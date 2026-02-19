using CarParkSpace.Data;
using CarParkSpace.Models;
using Microsoft.EntityFrameworkCore;

namespace CarParkSpace.Interfaces.parkSpaceParkingBooking
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;
        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }
     


        public async Task AddAsync(ParkingBooking parkingbooking)
        {
             _context.ParkingBookings.AddAsync(parkingbooking);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
           var booking = await _context.ParkingBookings.FindAsync(id);
            if(booking != null)
            {
                _context.ParkingBookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
            
        }

        public async Task<IEnumerable<ParkingBooking>> GetAllAsync()
        {
            return await _context.ParkingBookings.ToListAsync();
        }

        public async Task<IEnumerable<ParkingBooking>> GetByCustomerAsync(int customerId)
        {
           return await _context.ParkingBookings.Where(b => b.CustomerId == customerId).ToListAsync();
        }

        public async Task<ParkingBooking?> GetByIdAsync(int id)
        {
           return await _context.ParkingBookings.FindAsync(id);
        }

        public async Task<IEnumerable<ParkingBooking>> GetBySpaceAsync(int parkingSpaceId)
        {
          return  await _context.ParkingBookings.Where(b => b.ParkingSpaceId == parkingSpaceId).ToListAsync();
        }

        public async Task UpdateAsync(ParkingBooking parkingbooking)
        {
             _context.Update(parkingbooking);
            await _context.SaveChangesAsync();

        }
    }
}
