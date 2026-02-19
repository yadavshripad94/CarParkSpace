namespace CarParkSpace.Models
{
    public class UserSubscription
    {
        public int SubscriptionId { get; set; }
        public int UserId { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        // Navigation
        public User User { get; set; }
        public SubscriptionPlan Plan { get; set; }
        public DateTime CreatedDate { get; internal set; }
    }
}
