
using GuestHouseWebProject.Data;
using GuestHouseWebProject.Model.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Repository
{
    public class BedRepository : IBedRepository
    {
        private readonly ApplicationDbContext _context;

        public BedRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bed>> GetAllBedsAsync()
        {
            return await _context.Beds.Include(b => b.Room).ToListAsync();
        }

        public async Task<Bed> GetBedByIdAsync(int id)
        {
            return await _context.Beds.Include(b => b.Room).FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddBedAsync(Bed bed)
        {
            await _context.Beds.AddAsync(bed);
        }

        public async Task UpdateBedAsync(Bed bed)
        {
            _context.Beds.Update(bed);
        }

        public async Task DeleteBedAsync(Bed bed)
        {
            _context.Beds.Remove(bed);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<IEnumerable<Bed>> GetAvailableBedsAsync(int roomId, DateTime startDate, DateTime endDate)
        {
            // Sample logic: find beds in the room that are NOT booked in the given date range
            var bookedBedIds = await _context.Bookings
                .Where(b => b.RoomId == roomId &&
                            ((b.StartDate < endDate) && (b.EndDate > startDate)))
                .Select(b => b.BedId)
                .ToListAsync();

            return await _context.Beds
                .Where(b => b.RoomId == roomId && !bookedBedIds.Contains(b.Id))
                .ToListAsync();
        }
    }
}
