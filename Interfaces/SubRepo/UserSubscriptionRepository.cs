using CarParkSpace.Data;
using CarParkSpace.Models;
using Microsoft.EntityFrameworkCore;

namespace CarParkSpace.Interfaces.SubRepo
{
    // Ensure the UserSubscriptionRepository implements IUserSubscriptionRepository
    public class UserSubscriptionRepository : IUserSubscriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public UserSubscriptionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserSubscription?> GetByIdAsync(int id) =>
       await _context.UserSubscriptions.FindAsync(id);

        public async Task<IEnumerable<UserSubscription>> GetAllAsync() =>
            await _context.UserSubscriptions.ToListAsync();

        public async Task<IEnumerable<UserSubscription>> GetByUserAsync(int userId) =>
            await _context.UserSubscriptions.Where(s => s.UserId == userId).ToListAsync();

        public async Task AddAsync(UserSubscription subscription)
        {
            _context.UserSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UserSubscription subscription)
        {
            _context.UserSubscriptions.Update(subscription);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var sub = await _context.UserSubscriptions.FindAsync(id);
            if (sub != null)
            {
                _context.UserSubscriptions.Remove(sub);
                await _context.SaveChangesAsync();
            }
        }

    }
}
