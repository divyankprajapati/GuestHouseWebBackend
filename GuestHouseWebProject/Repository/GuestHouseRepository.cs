using GuestHouseWebProject.Data;
using GuestHouseWebProject.Model.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace GuestHouseWebProject.Repository
{
    public class GuestHouseRepository : IGuestHouseRepository
    {
        private readonly ApplicationDbContext _context;

        public GuestHouseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GuestHouses>> GetAllAsync()
        {
            return await _context.GuestHouses.ToListAsync();
        }

        public async Task<GuestHouses> GetByIdAsync(int id)
        {
            return await _context.GuestHouses
                                 .Include(g => g.Rooms)
                                 .Include(g => g.Bookings)
                                 .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<GuestHouses> AddAsync(GuestHouses guestHouse)
        {
            _context.GuestHouses.Add(guestHouse);
            await _context.SaveChangesAsync();
            return guestHouse;
        }

        public async Task<GuestHouses> UpdateAsync(GuestHouses guestHouse)
        {
            _context.GuestHouses.Update(guestHouse);
            await _context.SaveChangesAsync();
            return guestHouse;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.GuestHouses.FindAsync(id);
            if (existing == null)
                return false;

            _context.GuestHouses.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
