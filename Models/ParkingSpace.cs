namespace CarParkSpace.Models
{
    public class ParkingSpace
    {
        public int ParkingSpaceId { get; set; }
        public int OwnerId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }
        public int SupportedCarSizeId { get; set; }
        public decimal PricePerMonth { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation
        public User Owner { get; set; }
        public CarSize SupportedCarSize { get; set; }
        public ICollection<ParkingBooking> Bookings { get; set; }
        public ICollection<ParkingSpaceImage> Images { get; set; }
    }
}
