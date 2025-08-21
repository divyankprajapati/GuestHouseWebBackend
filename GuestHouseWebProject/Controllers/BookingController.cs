using Microsoft.AspNetCore.Mvc;
using GuestHouseWebProject.DTOS.GuestHouseBookingApplication.Models.DTOs;
using GuestHouseWebProject.Services;
using ClosedXML.Excel;

namespace GuestHouseWebProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // GET: api/booking
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var bookings = await _bookingService.GetAllBookingsAsync();
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAll failed: {ex.Message}");
                return StatusCode(500, "Internal Server Error");
            }
        }


        // GET: api/booking/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);
                if (booking == null)
                {
                    return NotFound();
                }
                return Ok(booking);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetById failed: {ex.Message}");
                return StatusCode(500, "Internal Server Error");
            }
        }


        // GET: api/booking/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            try
            {
                var bookings = await _bookingService.GetAllBookingsAsync();
                var filtered = bookings.Where(b => b.UserId == userId);
                return Ok(filtered);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetByUser failed: {ex.Message}");
                return StatusCode(500, "Internal Server Error");
            }
        }

        // POST: api/booking?userId=1
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookingRequestDto dto, [FromQuery] int userId)
        {
            var created = await _bookingService.CreateBookingAsync(dto, userId);
            return Ok(created);
        }

        // PUT: api/booking/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BookingRequestDto dto)
        {
            var result = await _bookingService.UpdateBookingAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        // DELETE: api/booking/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bookingService.DeleteBookingAsync(id);
            return result ? NoContent() : NotFound();
        }

        // Add this at the top

[HttpGet("export")]
    public async Task<IActionResult> Export(
    [FromQuery] string address = null,
    [FromQuery] string guestHouseName = null,
    [FromQuery] string status = null,
    [FromQuery] DateTime? startDate = null,
    [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var bookings = await _bookingService.GetAllBookingsAsync();

            // Apply filters as before...
            if (!string.IsNullOrWhiteSpace(address))
                bookings = bookings.Where(b => b.Address?.Contains(address, StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(guestHouseName))
                bookings = bookings.Where(b => b.GuestHouseName?.Equals(guestHouseName, StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(status))
                bookings = bookings.Where(b => b.Status?.Equals(status, StringComparison.OrdinalIgnoreCase) == true);
            if (startDate.HasValue)
                bookings = bookings.Where(b => b.StartDate >= startDate.Value);
            if (endDate.HasValue)
                bookings = bookings.Where(b => b.EndDate <= endDate.Value);

            // Create Excel workbook
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Bookings");
                // Header
                worksheet.Cell(1, 1).Value = "Sr No.";
                worksheet.Cell(1, 2).Value = "Employee Name";
                worksheet.Cell(1, 3).Value = "Location";
                worksheet.Cell(1, 4).Value = "Guest House";
                worksheet.Cell(1, 5).Value = "Room";
                worksheet.Cell(1, 6).Value = "Bed";
                worksheet.Cell(1, 7).Value = "Check-In";
                worksheet.Cell(1, 8).Value = "Check-Out";
                worksheet.Cell(1, 9).Value = "Status";
                // Data
                int i = 2;
                int sr = 1;
                foreach (var b in bookings)
                {
                    worksheet.Cell(i, 1).Value = sr++;
                    worksheet.Cell(i, 2).Value = b.UserFullName;
                    worksheet.Cell(i, 3).Value = b.Address;
                    worksheet.Cell(i, 4).Value = b.GuestHouseName;
                    worksheet.Cell(i, 5).Value = b.RoomName;
                    worksheet.Cell(i, 6).Value = b.BedNumber;
                    worksheet.Cell(i, 7).Value = b.StartDate.ToString("yyyy-MM-dd");
                    worksheet.Cell(i, 8).Value = b.EndDate.ToString("yyyy-MM-dd");
                    worksheet.Cell(i, 9).Value = b.Status;
                    i++;
                }
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "booking-report.xlsx");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Export failed: {ex.Message}");
            return StatusCode(500, "Internal Server Error while exporting data.");
        }
    }
    // GET: api/booking/report
    [HttpGet("report")]
        public async Task<IActionResult> GetReport(
            [FromQuery] string address = null,
            [FromQuery] string guestHouseName = null,
            [FromQuery] string status = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var bookings = await _bookingService.GetAllBookingsAsync();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(address))
                    bookings = bookings.Where(b => b.Address?.Contains(address, StringComparison.OrdinalIgnoreCase) == true);
                if (!string.IsNullOrWhiteSpace(guestHouseName))
                    bookings = bookings.Where(b => b.GuestHouseName?.Equals(guestHouseName, StringComparison.OrdinalIgnoreCase) == true);
                if (!string.IsNullOrWhiteSpace(status))
                    bookings = bookings.Where(b => b.Status?.Equals(status, StringComparison.OrdinalIgnoreCase) == true);
                if (startDate.HasValue)
                    bookings = bookings.Where(b => b.StartDate >= startDate.Value);
                if (endDate.HasValue)
                    bookings = bookings.Where(b => b.EndDate <= endDate.Value);

                return Ok(bookings);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Report failed: {ex.Message}");
                return StatusCode(500, "Internal Server Error while fetching report.");
            }
        }
    }
}
