using CarParkSpace.Models;

namespace CarParkSpace.Interfaces.SubRepo
{
    public interface IUserSubscriptionRepository
    {
        Task<UserSubscription?> GetByIdAsync(int id);
        Task<IEnumerable<UserSubscription>> GetAllAsync();
        Task<IEnumerable<UserSubscription>> GetByUserAsync(int userId);
        Task AddAsync(UserSubscription subscription);
        Task UpdateAsync(UserSubscription subscription);
        Task DeleteAsync(int id);

    }
}
