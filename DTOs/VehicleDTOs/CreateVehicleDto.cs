namespace CarParkSpace.DTOs.VehicleDTOs
{
    public class CreateVehicleDto
    {
        public int UserId { get; set; }
        public string VehicleNumber { get; set; } = string.Empty;
        public string VehicleBrand { get; set; } = string.Empty;
        public string VehicleModel { get; set; } = string.Empty;
        public int CarSizeId { get; set; }
    }
}
