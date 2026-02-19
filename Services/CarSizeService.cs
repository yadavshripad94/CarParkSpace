using CarParkSpace.DTOs;
using CarParkSpace.DTOs.CarSize;
using CarParkSpace.Interfaces.SizeofCar;
using CarParkSpace.Models;

namespace CarParkSpace.Services
{
    public class CarSizeService
    {
        private readonly ICarSizeRepository _carSizeRepository;

        public CarSizeService(ICarSizeRepository carSizeRepository)
        {
            _carSizeRepository = carSizeRepository;
        }

        public async Task<IEnumerable<CarSizeDto>> GetAllCarSizesAsync()
        {
            var sizes = await _carSizeRepository.GetAllAsync();
            return sizes.Select(s => new CarSizeDto
            {
                CarSizeId = s.CarSizeId,
                SizeName = s.SizeName
            });
        }

        public async Task<CarSizeDto?> GetCarSizeByIdAsync(int id)
        {
            var size = await _carSizeRepository.GetByIdAsync(id);
            if (size == null) return null;

            return new CarSizeDto
            {
                CarSizeId = size.CarSizeId,
                SizeName = size.SizeName
            };
        }

        public async Task CreateCarSizeAsync(CreateCarSizeDto dto)
        {
            var carSize = new CarSize { SizeName = dto.SizeName };
            await _carSizeRepository.AddAsync(carSize);
        }

        public async Task<bool> UpdateCarSizeAsync(int id, UpdateCarSizeDto dto)
        {
            var carSize = await _carSizeRepository.GetByIdAsync(id);
            if (carSize == null) return false;

            carSize.SizeName = dto.SizeName;
            await _carSizeRepository.UpdateAsync(carSize);
            return true;
        }

        public async Task<bool> DeleteCarSizeAsync(int id)
        {
            var carSize = await _carSizeRepository.GetByIdAsync(id);
            if (carSize == null) return false;

            await _carSizeRepository.DeleteAsync(id);
            return true;
        }
    }
}
