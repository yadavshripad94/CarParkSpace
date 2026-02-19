using CarParkSpace.DTOs;
using CarParkSpace.Interfaces.Roles;
using CarParkSpace.Models;

namespace CarParkSpace.Services
{
    public class RoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<IEnumerable<RoleDTOs>> GetAllRolesAsync()
        {
            var roles = await _roleRepository.GetAllAsync();

            return roles.Select(r => new RoleDTOs
            {
                RoleId = r.RoleId,
                RoleName = r.RoleName
            });
        }

        public async Task<RoleDTOs?> GetRoleByIdAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return null;

            return new RoleDTOs
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName
            };
        }

        public async Task CreateRoleAsync(CreateRoleDto dto)
        {
            var role = new Role
            {
                RoleName = dto.RoleName
            };

            await _roleRepository.AddAsync(role);
        }

        public async Task<bool> UpdateRoleAsync(int id, UpdateRoleDto dto)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return false;

            role.RoleName = dto.RoleName;

            await _roleRepository.UpdateAsync(role);
            return true;
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return false;

            await _roleRepository.DeleteAsync(id);
            return true;
        }
    }
}

