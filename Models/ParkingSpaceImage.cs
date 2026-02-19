namespace CarParkSpace.Models
{
    public class ParkingSpaceImage
    {
        public int ImageId { get; set; }
        public int ParkingSpaceId { get; set; }
        public string ImageUrl { get; set; }

        // Navigation
        public ParkingSpace ParkingSpace { get; set; }
    }
}
