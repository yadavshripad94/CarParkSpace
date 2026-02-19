namespace CarParkSpace.DTOs
{
    public class CreateParkingSpaceDto
    {
        public int OwnerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
        public int SupportedCarSizeId { get; set; }
        public decimal PricePerMonth { get; set; }
        public bool IsAvailable { get; set; }

    }
}
