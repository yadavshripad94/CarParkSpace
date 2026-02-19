namespace CarParkSpace.DTOs
{
    public class SubscriptionPlanDto
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public int MaxParkingViewLimit { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
