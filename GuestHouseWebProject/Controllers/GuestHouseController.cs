using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestHouseController : ControllerBase
    {
        private readonly IGuestHouseService _guestHouseService;

        public GuestHouseController(IGuestHouseService guestHouseService)
        {
            _guestHouseService = guestHouseService;
        }

        // GET: api/GuestHouse
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _guestHouseService.GetAllAsync();
            return Ok(result);
        }

        // GET: api/GuestHouse/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _guestHouseService.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // POST: api/GuestHouse
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateGuestHouseDto dto)
        {
            var created = await _guestHouseService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/GuestHouse/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGuestHouseDto dto)
        {
            var updated = await _guestHouseService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // DELETE: api/GuestHouse/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _guestHouseService.DeleteAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
