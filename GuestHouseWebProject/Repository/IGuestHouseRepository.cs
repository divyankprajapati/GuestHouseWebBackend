using GuestHouseWebProject.Model.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Repository
{
    public interface IGuestHouseRepository
    {
        Task<IEnumerable<GuestHouses>> GetAllAsync();
        Task<GuestHouses> GetByIdAsync(int id);
        Task<GuestHouses> AddAsync(GuestHouses guestHouse);
        Task<GuestHouses> UpdateAsync(GuestHouses guestHouse);
        Task<bool> DeleteAsync(int id);
    }
}
