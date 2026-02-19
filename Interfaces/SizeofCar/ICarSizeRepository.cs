using CarParkSpace.Models;

namespace CarParkSpace.Interfaces.SizeofCar
{
    public interface ICarSizeRepository
    {
        Task<CarSize?> GetByIdAsync(int id);
        Task<IEnumerable<CarSize>> GetAllAsync();
        Task AddAsync(CarSize carSize);
        Task UpdateAsync(CarSize carSize);
        Task DeleteAsync(int id);
    }

}

