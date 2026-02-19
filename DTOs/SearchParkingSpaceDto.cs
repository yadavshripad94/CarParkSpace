namespace CarParkSpace.DTOs
{
    public class SearchParkingSpaceDto
    {
        public string City { get; set; } = string.Empty;
        public int CarSizeId { get; set; }
        public decimal MaxPricePerMonth { get; set; }
        public bool IsAvailable { get; set; }

    }
}
