using CarParkSpace.DTOs.VehicleDTOs;

namespace CarParkSpace.Interfaces.ParkSpaceViewRepo
{
    public interface IParkingSpaceViewRepository
    {
        Task<ParkingSpaceView?> GetByIdAsync(int id);
        Task<IEnumerable<ParkingSpaceView>> GetAllAsync();
        Task<IEnumerable<ParkingSpaceView>> GetByUserAsync(int userId);
        Task<IEnumerable<ParkingSpaceView>> GetBySpaceAsync(int parkingSpaceId);
        Task AddAsync(ParkingSpaceView view);
        Task UpdateAsync(ParkingSpaceView view);
        Task DeleteAsync(int id);

    }
}
