using CarParkSpace.DTOs;
using CarParkSpace.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarParkSpace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParkingSpacesController : ControllerBase
    {
        private readonly ParkingSpaceService _service;

        public ParkingSpacesController(ParkingSpaceService service)
        {
            _service = service;
        }

        [HttpPost("create-parking-space")]
        public async Task<IActionResult> CreateParkingSpace([FromBody] CreateParkingSpaceDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(new { message = "Parking space created successfully" });
        }

        [HttpGet("get-all-parking-spaces")]
        public async Task<IActionResult> GetAllParkingSpaces()
        {
            var spaces = await _service.GetAllAsync();
            return Ok(spaces);
        }

        [HttpGet("get-parking-space-by-id/{id}")]
        public async Task<IActionResult> GetParkingSpaceById(int id)
        {
            var space = await _service.GetByIdAsync(id);
            if (space == null) return NotFound(new { message = "Parking space not found" });
            return Ok(space);
        }

        [HttpGet("get-owner-parking-spaces/{ownerId}")]
        public async Task<IActionResult> GetOwnerParkingSpaces(int ownerId)
        {
            var spaces = await _service.GetByOwnerAsync(ownerId);
            return Ok(spaces);
        }

        [HttpPost("search-parking-spaces")]
        public async Task<IActionResult> SearchParkingSpaces([FromBody] SearchParkingSpaceDto dto)
        {
            var spaces = await _service.SearchAsync(dto);
            return Ok(spaces);
        }

        [HttpPut("update-parking-space/{id}")]
        public async Task<IActionResult> UpdateParkingSpace(int id, [FromBody] UpdateParkingSpaceDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated) return NotFound(new { message = "Parking space not found" });

            return Ok(new { message = "Parking space updated successfully" });
        }

        [HttpDelete("delete-parking-space/{id}")]
        public async Task<IActionResult> DeleteParkingSpace(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(new { message = "Parking space not found" });

            return Ok(new { message = "Parking space deleted successfully" });
        }
    }
}
