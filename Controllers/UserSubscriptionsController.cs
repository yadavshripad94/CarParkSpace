using CarParkSpace.DTOs.UserSubDto;
using CarParkSpace.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarParkSpace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserSubscriptionsController : ControllerBase
    {
        private readonly UserSubscriptionService _service;

        public UserSubscriptionsController(UserSubscriptionService service)
        {
            _service = service;
        }

        [HttpPost("create-subscription")]
        public async Task<IActionResult> CreateSubscription([FromBody] CreateUserSubscriptionDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(new { message = "User subscription created successfully" });
        }

        [HttpGet("get-all-subscriptions")]
        public async Task<IActionResult> GetAllSubscriptions()
        {
            var subs = await _service.GetAllAsync();
            return Ok(subs);
        }

        [HttpGet("get-subscription-by-id/{id}")]
        public async Task<IActionResult> GetSubscriptionById(int id)
        {
            var sub = await _service.GetByIdAsync(id);
            if (sub == null) return NotFound(new { message = "Subscription not found" });
            return Ok(sub);
        }

        [HttpGet("get-subscriptions-by-user/{userId}")]
        public async Task<IActionResult> GetSubscriptionsByUser(int userId)
        {
            var subs = await _service.GetByUserAsync(userId);
            return Ok(subs);
        }

        [HttpPut("update-subscription/{id}")]
        public async Task<IActionResult> UpdateSubscription(int id, [FromBody] UpdateUserSubscriptionDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated) return NotFound(new { message = "Subscription not found" });

            return Ok(new { message = "User subscription updated successfully" });
        }

        [HttpDelete("delete-subscription/{id}")]
        public async Task<IActionResult> DeleteSubscription(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(new { message = "Subscription not found" });

            return Ok(new { message = "User subscription deleted successfully" });
        }
    }
}
