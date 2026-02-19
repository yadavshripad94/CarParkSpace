using CarParkSpace.Models;

namespace CarParkSpace.Interfaces.parkSpaceParkingSpaces
{
    public interface IParkingSpaceRepository
    {
        Task<ParkingSpace?> GetByIdAsync(int id);
        Task<IEnumerable<ParkingSpace>> GetAllAsync();
        Task<IEnumerable<ParkingSpace>> GetByOwnerAsync(int ownerId);
        Task<IEnumerable<ParkingSpace>> SearchAsync(string city, int carSizeId, decimal maxPrice, bool isAvailable);
        Task AddAsync(ParkingSpace parkingSpace);
        Task UpdateAsync(ParkingSpace parkingSpace);
        Task DeleteAsync(int id);

    }
}
