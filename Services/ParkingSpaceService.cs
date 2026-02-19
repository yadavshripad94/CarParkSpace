using CarParkSpace.DTOs;
using CarParkSpace.Interfaces.parkSpaceParkingSpaces;
using CarParkSpace.Models;

namespace CarParkSpace.Services
{
    public class ParkingSpaceService
    {
        private readonly IParkingSpaceRepository _repository;

        public ParkingSpaceService(IParkingSpaceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ParkingSpaceDto>> GetAllAsync()
        {
            var spaces = await _repository.GetAllAsync();
            return spaces.Select(p => new ParkingSpaceDto
            {
                ParkingSpaceId = p.ParkingSpaceId,
                OwnerId = p.OwnerId,
                Title = p.Title,
                Description = p.Description,
                AddressLine1 = p.AddressLine1,
                AddressLine2 = p.AddressLine2,
                City = p.City,
                Pincode = p.Pincode,
                SupportedCarSizeId = p.SupportedCarSizeId,
                PricePerMonth = p.PricePerMonth,
                IsAvailable = p.IsAvailable,
                CreatedDate = p.CreatedDate
            });
        }

        public async Task<ParkingSpaceDto?> GetByIdAsync(int id)
        {
            var p = await _repository.GetByIdAsync(id);
            if (p == null) return null;

            return new ParkingSpaceDto
            {
                ParkingSpaceId = p.ParkingSpaceId,
                OwnerId = p.OwnerId,
                Title = p.Title,
                Description = p.Description,
                AddressLine1 = p.AddressLine1,
                AddressLine2 = p.AddressLine2,
                City = p.City,
                Pincode = p.Pincode,
                SupportedCarSizeId = p.SupportedCarSizeId,
                PricePerMonth = p.PricePerMonth,
                IsAvailable = p.IsAvailable,
                CreatedDate = p.CreatedDate
            };
        }

        public async Task<IEnumerable<ParkingSpaceDto>> GetByOwnerAsync(int ownerId)
        {
            var spaces = await _repository.GetByOwnerAsync(ownerId);
            return spaces.Select(p => new ParkingSpaceDto
            {
                ParkingSpaceId = p.ParkingSpaceId,
                OwnerId = p.OwnerId,
                Title = p.Title,
                Description = p.Description,
                AddressLine1 = p.AddressLine1,
                AddressLine2 = p.AddressLine2,
                City = p.City,
                Pincode = p.Pincode,
                SupportedCarSizeId = p.SupportedCarSizeId,
                PricePerMonth = p.PricePerMonth,
                IsAvailable = p.IsAvailable,
                CreatedDate = p.CreatedDate
            });
        }

        public async Task<IEnumerable<ParkingSpaceDto>> SearchAsync(SearchParkingSpaceDto dto)
        {
            var spaces = await _repository.SearchAsync(dto.City, dto.CarSizeId, dto.MaxPricePerMonth, dto.IsAvailable);
            return spaces.Select(p => new ParkingSpaceDto
            {
                ParkingSpaceId = p.ParkingSpaceId,
                OwnerId = p.OwnerId,
                Title = p.Title,
                Description = p.Description,
                AddressLine1 = p.AddressLine1,
                AddressLine2 = p.AddressLine2,
                City = p.City,
                Pincode = p.Pincode,
                SupportedCarSizeId = p.SupportedCarSizeId,
                PricePerMonth = p.PricePerMonth,
                IsAvailable = p.IsAvailable,
                CreatedDate = p.CreatedDate
            });
        }

        public async Task CreateAsync(CreateParkingSpaceDto dto)
        {
            var space = new ParkingSpace
            {
                OwnerId = dto.OwnerId,
                Title = dto.Title,
                Description = dto.Description,
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                City = dto.City,
                Pincode = dto.Pincode,
                SupportedCarSizeId = dto.SupportedCarSizeId,
                PricePerMonth = dto.PricePerMonth,
                IsAvailable = dto.IsAvailable,
                CreatedDate = DateTime.UtcNow
            };
            await _repository.AddAsync(space);
        }

        public async Task<bool> UpdateAsync(int id, UpdateParkingSpaceDto dto)
        {
            var space = await _repository.GetByIdAsync(id);
            if (space == null) return false;

            space.Title = dto.Title;
            space.Description = dto.Description;
            space.AddressLine1 = dto.AddressLine1;
            space.AddressLine2 = dto.AddressLine2;
            space.City = dto.City;
            space.Pincode = dto.Pincode;
            space.SupportedCarSizeId = dto.SupportedCarSizeId;
            space.PricePerMonth = dto.PricePerMonth;
            space.IsAvailable = dto.IsAvailable;

            await _repository.UpdateAsync(space);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var space = await _repository.GetByIdAsync(id);
            if (space == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
 }
