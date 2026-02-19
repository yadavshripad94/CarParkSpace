namespace CarParkSpace.DTOs
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public int ParkingSpaceId { get; set; }
        public int CustomerId { get; set; }
        public int VehicleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyPrice { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

    }
}
