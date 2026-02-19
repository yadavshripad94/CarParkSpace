using CarParkSpace.DTOs;
using CarParkSpace.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarParkSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly RoleService _roleService;

        public RolesController(RoleService roleService)
        {
            _roleService = roleService;
        }

        //  Create Role
        [HttpPost("create-role")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto)
        {
            await _roleService.CreateRoleAsync(dto);
            return Ok(new { message = "Role created successfully" });
        }

        //  Get All Roles
        [HttpGet("get-all-roles")]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        //  Get Role by Id
        [HttpGet("get-role-by-id/{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null) return NotFound(new { message = "Role not found" });
            return Ok(role);
        }

        //  Update Role
        [HttpPut("update-role/{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
        {
            var updated = await _roleService.UpdateRoleAsync(id, dto);
            if (!updated) return NotFound(new { message = "Role not found" });

            return Ok(new { message = "Role updated successfully" });
        }

        //  Delete Role
        [HttpDelete("delete-role/{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var deleted = await _roleService.DeleteRoleAsync(id);
            if (!deleted) return NotFound(new { message = "Role not found" });

            return Ok(new { message = "Role deleted successfully" });
        }


    }
}
