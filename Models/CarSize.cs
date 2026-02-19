using System.ComponentModel.DataAnnotations;

namespace CarParkSpace.Models
{
    public class CarSize
    {
        
        public int CarSizeId { get; set; }
        public string SizeName { get; set; }

        // Navigation
        public ICollection<Vehicle> Vehicles { get; set; }
        public ICollection<ParkingSpace> ParkingSpaces { get; set; }
    }
}
