namespace CarParkSpace.DTOs
{
    public class RoleDTOs
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }

    public class CreateRoleDto
    {
        public string RoleName { get; set; } = string.Empty;
    }

    public class UpdateRoleDto
    {
        public string RoleName { get; set; } = string.Empty;
    }

}
