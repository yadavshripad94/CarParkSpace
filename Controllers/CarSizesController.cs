using CarParkSpace.DTOs.CarSize;
using CarParkSpace.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarParkSpace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarSizesController : ControllerBase
    {
        private readonly CarSizeService _carSizeService;

        public CarSizesController(CarSizeService carSizeService)
        {
            _carSizeService = carSizeService;
        }

        //  Create Car Size
        [HttpPost("create-car-size")]
        public async Task<IActionResult> CreateCarSize([FromBody] CreateCarSizeDto dto)
        {
            await _carSizeService.CreateCarSizeAsync(dto);
            return Ok(new { message = "Car size created successfully" });
        }

        //  Get All Car Sizes
        [HttpGet("get-all-car-sizes")]
        public async Task<IActionResult> GetAllCarSizes()
        {
            var sizes = await _carSizeService.GetAllCarSizesAsync();
            return Ok(sizes);
        }

        //  Get Car Size by Id
        [HttpGet("get-car-size-by-id/{id}")]
        public async Task<IActionResult> GetCarSizeById(int id)
        {
            var size = await _carSizeService.GetCarSizeByIdAsync(id);
            if (size == null) return NotFound(new { message = "Car size not found" });
            return Ok(size);
        }

        //  Update Car Size
        [HttpPut("update-car-size/{id}")]
        public async Task<IActionResult> UpdateCarSize(int id, [FromBody] UpdateCarSizeDto dto)
        {
            var updated = await _carSizeService.UpdateCarSizeAsync(id, dto);
            if (!updated) return NotFound(new { message = "Car size not found" });

            return Ok(new { message = "Car size updated successfully" });
        }

        //  Delete Car Size
        [HttpDelete("delete-car-size/{id}")]
        public async Task<IActionResult> DeleteCarSize(int id)
        {
            var deleted = await _carSizeService.DeleteCarSizeAsync(id);
            if (!deleted) return NotFound(new { message = "Car size not found" });

            return Ok(new { message = "Car size deleted successfully" });
        }
    }
}
