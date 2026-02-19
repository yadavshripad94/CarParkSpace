namespace CarParkSpace.DTOs
{
    public class UpdateSubscriptionPlanDto
    {
        public string PlanName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public int MaxParkingViewLimit { get; set; }

    }
}
