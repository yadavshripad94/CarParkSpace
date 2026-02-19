namespace CarParkSpace.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public int UserId { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleBrand { get; set; }
        public string VehicleModel { get; set; }
        public int CarSizeId { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation
        public User User { get; set; }
        public CarSize CarSize { get; set; }
        public ICollection<ParkingBooking> Bookings { get; set; }
    }
}
