namespace CarParkSpace.Models
{
    public class ParkingBooking
    {
        public int BookingId { get; set; }
        public int ParkingSpaceId { get; set; }
        public int CustomerId { get; set; }
        public int VehicleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyPrice { get; set; }
        public string BookingStatus { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation
        public ParkingSpace ParkingSpace { get; set; }
        public User Customer { get; set; }
        public Vehicle Vehicle { get; set; }
    }
}
