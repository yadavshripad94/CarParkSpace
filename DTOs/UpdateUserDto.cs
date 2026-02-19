namespace CarParkSpace.DTOs
{
    public class UpdateUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string City { get; set; } = string.Empty;
        public bool IsActive { get; set; }

    }
}
