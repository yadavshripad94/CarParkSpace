namespace CarParkSpace.DTOs.ParkSpaceViewsDto
{
    public class ParkingSpaceViewDto
    {
        public int ViewId { get; set; }
        public int ParkingSpaceId { get; set; }
        public int UserId { get; set; }
        public DateTime ViewedDate { get; set; }
    }
}
