namespace CarParkSpace.DTOs.UserSubDto
{
    public class CreateUserSubscriptionDto
    {
        public int UserId { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}
