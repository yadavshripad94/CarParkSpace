namespace CarParkSpace.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public string City { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation
        public Role Role { get; set; }
        public ICollection<Vehicle> Vehicles { get; set; }
        public ICollection<ParkingSpace> OwnedParkingSpaces { get; set; }
        public ICollection<ParkingBooking> Bookings { get; set; }
        public ICollection<UserSubscription> Subscriptions { get; set; }
    }

}
