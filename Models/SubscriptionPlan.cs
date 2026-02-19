namespace CarParkSpace.Models
{
    public class SubscriptionPlan
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public int MaxParkingViewLimit { get; set; }
        public DateTime CreatedDate { get; set; }

        public ICollection<UserSubscription> UserSubscriptions { get; set; }
    }
}
