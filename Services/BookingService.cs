using CarParkSpace.DTOs;
using CarParkSpace.Interfaces.parkSpaceParkingBooking;
using CarParkSpace.Models;

namespace CarParkSpace.Services
{
    public class BookingService
    {
        private readonly IBookingRepository _bookingRepository;
            public BookingService(IBookingRepository bookingRepository)
            {
                _bookingRepository = bookingRepository;
            }
        public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
        {            
            var bookings = await _bookingRepository.GetAllAsync();
            return bookings.Select(b => new BookingDto
            {
                BookingId = b.BookingId,
                ParkingSpaceId = b.ParkingSpaceId,
                CustomerId = b.CustomerId,
                VehicleId = b.VehicleId,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                MonthlyPrice = b.MonthlyPrice,
                BookingStatus = b.BookingStatus,
                CreatedDate = b.CreatedDate

            });
        }

        public async Task<BookingDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) return null;
            return new BookingDto
            {
                BookingId = booking.BookingId,
                ParkingSpaceId = booking.ParkingSpaceId,
                CustomerId = booking.CustomerId,
                VehicleId = booking.VehicleId,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                MonthlyPrice = booking.MonthlyPrice,
                BookingStatus = booking.BookingStatus,
                CreatedDate = booking.CreatedDate
            };
        }
        public async Task<IEnumerable<BookingDto>> GetBookingsByCustomerAsync(int customerId)
        {             var bookings = await _bookingRepository.GetByCustomerAsync(customerId);
            return bookings.Select(b => new BookingDto
            {
                BookingId = b.BookingId,
                ParkingSpaceId = b.ParkingSpaceId,
                CustomerId = b.CustomerId,
                VehicleId = b.VehicleId,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                MonthlyPrice = b.MonthlyPrice,
                BookingStatus = b.BookingStatus,
                CreatedDate = b.CreatedDate
            });
        }

        public async Task<IEnumerable<BookingDto>> GetBookingsBySpaceAsync(int parkingSpaceId)
        {
            var bookings = await _bookingRepository.GetBySpaceAsync(parkingSpaceId);
            return bookings.Select(b => new BookingDto
            {
                BookingId = b.BookingId,
                ParkingSpaceId = b.ParkingSpaceId,
                CustomerId = b.CustomerId,
                VehicleId = b.VehicleId,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                MonthlyPrice = b.MonthlyPrice,
                BookingStatus = b.BookingStatus,
                CreatedDate = b.CreatedDate
            });
        }

        public async Task CreateBookingAsync(CreateBookingDto dto)
        {
            var booking = new ParkingBooking
            {
                ParkingSpaceId = dto.ParkingSpaceId,
                CustomerId = dto.CustomerId,
                VehicleId = dto.VehicleId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                MonthlyPrice = dto.MonthlyPrice,
                BookingStatus = dto.BookingStatus,
                CreatedDate = DateTime.UtcNow
            };
            await _bookingRepository.AddAsync(booking);
        }

        public async Task<bool> UpdateBookingAsync(int id, UpdateBookingDto dto)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) return false;

            booking.ParkingSpaceId = dto.ParkingSpaceId;
            booking.CustomerId = dto.CustomerId;
            booking.VehicleId = dto.VehicleId;
            booking.StartDate = dto.StartDate;
            booking.EndDate = dto.EndDate;
            booking.MonthlyPrice = dto.MonthlyPrice;
            booking.BookingStatus = dto.BookingStatus;

            await _bookingRepository.UpdateAsync(booking);
            return true;

        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) return false;

            await _bookingRepository.DeleteAsync(id);
            return true;
        }

    }
}
