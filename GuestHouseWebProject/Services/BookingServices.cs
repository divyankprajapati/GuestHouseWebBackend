using AutoMapper;
using GuestHouseWebProject.DTOS.GuestHouseBookingApplication.Models.DTOs;
using GuestHouseWebProject.Model.Entity;
using GuestHouseWebProject.Model.Enum;
using GuestHouseWebProject.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace GuestHouseWebProject.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IBedRepository _bedRepository;
        private readonly IMapper _mapper;

        public BookingService(
            IBookingRepository bookingRepository,
            IBedRepository bedRepository,
            IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _bedRepository = bedRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync()
        {
            // Ensure navigation properties are loaded so DTO gets BedNumber and UserFullName
            var bookings = await _bookingRepository.Query()
                .Include(b => b.Bed)
                .Include(b => b.User)
                .Include(b => b.Room)
                .Include(b => b.GuestHouse)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingResponseDto>>(bookings);
        }

        public async Task<BookingResponseDto> GetBookingByIdAsync(int id)
        {
            var booking = await _bookingRepository.Query()
                .Include(b => b.Bed)
                .Include(b => b.User)
                .Include(b => b.Room)
                .Include(b => b.GuestHouse)
                .FirstOrDefaultAsync(b => b.Id == id);

            return booking == null ? null : _mapper.Map<BookingResponseDto>(booking);
        }

        public async Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto bookingDto)
        {
            var bed = await _bedRepository.GetBedByIdAsync(bookingDto.BedId);
            if (bed == null)
            {
                throw new Exception($"Invalid BedId: {bookingDto.BedId}");
            }

            var booking = _mapper.Map<Booking>(bookingDto);
            await _bookingRepository.AddBookingAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            // Reload with navigation properties for correct mapping
            var bookingWithNavs = await _bookingRepository.Query()
                .Include(b => b.Bed)
                .Include(b => b.User)
                .Include(b => b.Room)
                .Include(b => b.GuestHouse)
                .FirstOrDefaultAsync(b => b.Id == booking.Id);

            return _mapper.Map<BookingResponseDto>(bookingWithNavs);
        }

        public async Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto bookingDto, int userId)
        {
            var bed = await _bedRepository.GetBedByIdAsync(bookingDto.BedId);
            if (bed == null)
            {
                throw new Exception($"Invalid BedId: {bookingDto.BedId}");
            }

            var booking = _mapper.Map<Booking>(bookingDto);
            booking.UserId = userId;

            if (string.IsNullOrWhiteSpace(booking.AdminRemarks))
            {
                booking.AdminRemarks = "Pending";
            }

            await _bookingRepository.AddBookingAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            // Reload with navigation properties for correct mapping
            var bookingWithNavs = await _bookingRepository.Query()
                .Include(b => b.Bed)
                .Include(b => b.User)
                .Include(b => b.Room)
                .Include(b => b.GuestHouse)
                .FirstOrDefaultAsync(b => b.Id == booking.Id);

            return _mapper.Map<BookingResponseDto>(bookingWithNavs);
        }

        public async Task<bool> UpdateBookingAsync(int id, BookingRequestDto bookingDto)
        {
            var existingBooking = await _bookingRepository.Query()
                .Include(b => b.Bed)
                .Include(b => b.User)
                .Include(b => b.Room)
                .Include(b => b.GuestHouse)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (existingBooking == null) return false;

            var bed = await _bedRepository.GetBedByIdAsync(bookingDto.BedId);
            if (bed == null)
            {
                throw new Exception($"Invalid BedId: {bookingDto.BedId}");
            }

            _mapper.Map(bookingDto, existingBooking);
            await _bookingRepository.UpdateBookingAsync(existingBooking);
            return await _bookingRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(id);
            if (booking == null) return false;

            await _bookingRepository.DeleteBookingAsync(booking);
            return await _bookingRepository.SaveChangesAsync();
        }

        public async Task<bool> ApproveOrRejectAsync(ApproveRejectBookingDto dto)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(dto.BookingId);
            if (booking == null) return false;

            booking.Status = dto.IsApproved ? BookingStatus.Approved : BookingStatus.Rejected;
            booking.AdminRemarks = dto.AdminRemarks;
            booking.DecisionDate = DateTime.UtcNow;

            await _bookingRepository.UpdateBookingAsync(booking);
            return await _bookingRepository.SaveChangesAsync();
        }

        // Implemented for interface compatibility
        public async Task CreateBookingAsync(BookingResponseDto dto, int userId)
        {
            var bed = await _bedRepository.GetBedByIdAsync(dto.BedId);
            if (bed == null)
            {
                throw new Exception($"Invalid BedId: {dto.BedId}");
            }

            var booking = _mapper.Map<Booking>(dto);
            booking.UserId = userId;
            await _bookingRepository.AddBookingAsync(booking);
            await _bookingRepository.SaveChangesAsync();
        }
    }
}