using CarParkSpace.DTOs.VehicleDTOs;
using CarParkSpace.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarParkSpace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly VehicleService _vehicleService;

        public VehiclesController(VehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpPost("create-vehicle")]
        public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleDto dto)
        {
            await _vehicleService.CreateVehicleAsync(dto);
            return Ok(new { message = "Vehicle created successfully" });
        }

        [HttpGet("get-all-vehicles")]
        public async Task<IActionResult> GetAllVehicles()
        {
            var vehicles = await _vehicleService.GetAllVehiclesAsync();
            return Ok(vehicles);
        }

        [HttpGet("get-vehicle-by-id/{id}")]
        public async Task<IActionResult> GetVehicleById(int id)
        {
            var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
            if (vehicle == null) return NotFound(new { message = "Vehicle not found" });
            return Ok(vehicle);
        }

        [HttpGet("get-vehicles-by-user/{userId}")]
        public async Task<IActionResult> GetVehiclesByUser(int userId)
        {
            var vehicles = await _vehicleService.GetVehiclesByUserAsync(userId);
            return Ok(vehicles);
        }

        [HttpPut("update-vehicle/{id}")]
        public async Task<IActionResult> UpdateVehicle(int id, [FromBody] UpdateVehicleDto dto)
        {
            var updated = await _vehicleService.UpdateVehicleAsync(id, dto);
            if (!updated) return NotFound(new { message = "Vehicle not found" });

            return Ok(new { message = "Vehicle updated successfully" });
        }

        [HttpDelete("delete-vehicle/{id}")]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var deleted = await _vehicleService.DeleteVehicleAsync(id);
            if (!deleted) return NotFound(new { message = "Vehicle not found" });

            return Ok(new { message = "Vehicle deleted successfully" });
        }
    }
}
