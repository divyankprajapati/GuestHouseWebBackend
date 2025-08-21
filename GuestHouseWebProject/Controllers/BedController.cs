using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BedController : ControllerBase
    {
        private readonly IBedService _bedService;

        public BedController(IBedService bedService)
        {
            _bedService = bedService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BedDto>>> GetAllBeds()
        {
            var beds = await _bedService.GetAllBedsAsync();
            return Ok(beds);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BedDto>> GetBedById(int id)
        {
            var bed = await _bedService.GetBedByIdAsync(id);
            if (bed == null) return NotFound();
            return Ok(bed);
        }

        [HttpPost]
        public async Task<ActionResult<BedDto>> CreateBed(CreateBedDto dto)
        {
            try
            {
                var newBed = await _bedService.CreateBedAsync(dto);
                return CreatedAtAction(nameof(GetBedById), new { id = newBed.Id }, newBed);
            }
            catch (InvalidOperationException ex) // For duplicate bed
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // For other errors
                return StatusCode(500, new { message = "An error occurred while creating the bed.", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBed(int id, UpdateBedDto dto)
        {
            var result = await _bedService.UpdateBedAsync(id, dto);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBed(int id)
        {
            var result = await _bedService.DeleteBedAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<BedDto>>> GetAvailableBeds(
            [FromQuery] int roomId,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var beds = await _bedService.GetAvailableBedsAsync(roomId, startDate, endDate);
            return Ok(beds);
        }
    }
}