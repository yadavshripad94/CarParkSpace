using CarParkSpace.DTOs;
using CarParkSpace.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarParkSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly BookingService _bookingService;
        public BookingsController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost("Create-booking")]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
        {
            await _bookingService.CreateBookingAsync(dto);
            return Ok(new { message = "Booking created successfully" });
        }

        [HttpGet("get-all-bookings")]
            public async Task<IActionResult> GetAllBookings()
            {
                var bookings = await _bookingService.GetAllBookingsAsync();
                return Ok(bookings);
            }
        [HttpGet("get-bookings-by-customer/{customerId}")]
        public async Task<IActionResult> GetBookingsByCustomer(int customerId)
        {   var bookings = await _bookingService.GetBookingsByCustomerAsync(customerId);
            return Ok(bookings);
        }

        [HttpGet("get-bookings-by-space/{parkingSpaceId}")]
        public async Task<IActionResult> GetBookingsBySpace(int parkingSpaceId)
        {
            var bookings = await _bookingService.GetBookingsBySpaceAsync(parkingSpaceId);
            return Ok(bookings);
        }

        [HttpGet("get-booking-by-id/{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null) return NotFound(new { message = "Booking not found" });
            return Ok(booking);
        }
        [HttpPut("update-booking/{id}")]
        public async Task<IActionResult> UpdateBooking(int id, [FromBody] UpdateBookingDto dto)
        {
            var updated = await _bookingService.UpdateBookingAsync(id, dto);
            if (!updated) return NotFound(new { message = "Booking not found" });

            return Ok(new { message = "Booking updated successfully" });
        }

        [HttpDelete("delete-booking/{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var deleted = await _bookingService.DeleteBookingAsync(id);
            if (!deleted) return NotFound(new { message = "Booking not found" });

            return Ok(new { message = "Booking deleted successfully" });
        }

    }
}
