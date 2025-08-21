using GuestHouseWebProject.DTOS.GuestHouseBookingApplication.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync();
        Task<BookingResponseDto> GetBookingByIdAsync(int id);
        Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto bookingDto, int userId);
        Task<bool> UpdateBookingAsync(int id, BookingRequestDto bookingDto);
        Task<bool> DeleteBookingAsync(int id);
        Task<bool> ApproveOrRejectAsync(ApproveRejectBookingDto dto);
        Task CreateBookingAsync(BookingResponseDto dto, int userId);
    }
}
