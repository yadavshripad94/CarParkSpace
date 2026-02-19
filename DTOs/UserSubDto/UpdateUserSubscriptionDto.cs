namespace CarParkSpace.DTOs.UserSubDto
{
    public class UpdateUserSubscriptionDto
    {
        public int PlanId { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

    }
}
