using CarParkSpace.DTOs.VehicleDTOs;
using CarParkSpace.Interfaces.Vehical;
using CarParkSpace.Models;

namespace CarParkSpace.Services
{
    public class VehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;

        public VehicleService(IVehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }

        public async Task<IEnumerable<VehicleDto>> GetAllVehiclesAsync()
        {
            var vehicles = await _vehicleRepository.GetAllAsync();
            return vehicles.Select(v => new VehicleDto
            {
                VehicleId = v.VehicleId,
                UserId = v.UserId,
                VehicleNumber = v.VehicleNumber,
                VehicleBrand = v.VehicleBrand,
                VehicleModel = v.VehicleModel,
                CarSizeId = v.CarSizeId,
                CreatedDate = v.CreatedDate
            });
        }

        public async Task<VehicleDto?> GetVehicleByIdAsync(int id)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id);
            if (vehicle == null) return null;

            return new VehicleDto
            {
                VehicleId = vehicle.VehicleId,
                UserId = vehicle.UserId,
                VehicleNumber = vehicle.VehicleNumber,
                VehicleBrand = vehicle.VehicleBrand,
                VehicleModel = vehicle.VehicleModel,
                CarSizeId = vehicle.CarSizeId,
                CreatedDate = vehicle.CreatedDate
            };
        }

        public async Task<IEnumerable<VehicleDto>> GetVehiclesByUserAsync(int userId)
        {
            var vehicles = await _vehicleRepository.GetByUserAsync(userId);
            return vehicles.Select(v => new VehicleDto
            {
                VehicleId = v.VehicleId,
                UserId = v.UserId,
                VehicleNumber = v.VehicleNumber,
                VehicleBrand = v.VehicleBrand,
                VehicleModel = v.VehicleModel,
                CarSizeId = v.CarSizeId,
                CreatedDate = v.CreatedDate
            });
        }

        public async Task CreateVehicleAsync(CreateVehicleDto dto)
        {
            var vehicle = new Vehicle
            {
                UserId = dto.UserId,
                VehicleNumber = dto.VehicleNumber,
                VehicleBrand = dto.VehicleBrand,
                VehicleModel = dto.VehicleModel,
                CarSizeId = dto.CarSizeId,
                CreatedDate = DateTime.UtcNow
            };
            await _vehicleRepository.AddAsync(vehicle);
        }

        public async Task<bool> UpdateVehicleAsync(int id, UpdateVehicleDto dto)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id);
            if (vehicle == null) return false;

            vehicle.VehicleNumber = dto.VehicleNumber;
            vehicle.VehicleBrand = dto.VehicleBrand;
            vehicle.VehicleModel = dto.VehicleModel;
            vehicle.CarSizeId = dto.CarSizeId;

            await _vehicleRepository.UpdateAsync(vehicle);
            return true;
        }

        public async Task<bool> DeleteVehicleAsync(int id)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id);
            if (vehicle == null) return false;

            await _vehicleRepository.DeleteAsync(id);
            return true;
        }

    }
}
