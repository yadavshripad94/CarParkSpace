using CarParkSpace.DTOs.UserSubDto;
using CarParkSpace.Interfaces.SubRepo;
using CarParkSpace.Models;

namespace CarParkSpace.Services
{
    public class UserSubscriptionService
    {
        private readonly IUserSubscriptionRepository _repository;

        public UserSubscriptionService(IUserSubscriptionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UserSubscriptionDto>> GetAllAsync()
        {
            var subs = await _repository.GetAllAsync();
            return subs.Select(s => new UserSubscriptionDto
            {
                SubscriptionId = s.SubscriptionId,
                UserId = s.UserId,
                PlanId = s.PlanId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsActive = s.IsActive,
                CreatedDate = s.CreatedDate
            });
        }

        public async Task<UserSubscriptionDto?> GetByIdAsync(int id)
        {
            var s = await _repository.GetByIdAsync(id);
            if (s == null) return null;

            return new UserSubscriptionDto
            {
                SubscriptionId = s.SubscriptionId,
                UserId = s.UserId,
                PlanId = s.PlanId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsActive = s.IsActive,
                CreatedDate = s.CreatedDate
            };
        }

        public async Task<IEnumerable<UserSubscriptionDto>> GetByUserAsync(int userId)
        {
            var subs = await _repository.GetByUserAsync(userId);
            return subs.Select(s => new UserSubscriptionDto
            {
                SubscriptionId = s.SubscriptionId,
                UserId = s.UserId,
                PlanId = s.PlanId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsActive = s.IsActive,
                CreatedDate = s.CreatedDate
            });
        }

        public async Task CreateAsync(CreateUserSubscriptionDto dto)
        {
            var sub = new UserSubscription
            {
                UserId = dto.UserId,
                PlanId = dto.PlanId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            await _repository.AddAsync(sub);
        }

        public async Task<bool> UpdateAsync(int id, UpdateUserSubscriptionDto dto)
        {
            var sub = await _repository.GetByIdAsync(id);
            if (sub == null) return false;

            sub.PlanId = dto.PlanId;
            sub.EndDate = dto.EndDate;
            sub.IsActive = dto.IsActive;

            await _repository.UpdateAsync(sub);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sub = await _repository.GetByIdAsync(id);
            if (sub == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
