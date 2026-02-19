using CarParkSpace.Models;

namespace CarParkSpace.Interfaces.parkSpaceParkingBooking
{
    public interface IBookingRepository
    {
        Task<ParkingBooking?> GetByIdAsync(int id);
        Task<IEnumerable<ParkingBooking>> GetAllAsync();
        Task<IEnumerable<ParkingBooking>> GetByCustomerAsync(int customerId);
        Task<IEnumerable<ParkingBooking>> GetBySpaceAsync(int parkingSpaceId);
        Task AddAsync(ParkingBooking parkingbooking);
        Task UpdateAsync(ParkingBooking parkingbooking);
        Task DeleteAsync(int id);

    }
}
