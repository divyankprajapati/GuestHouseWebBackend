using GuestHouseWebProject.Model.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Repository
{
    public interface IRoomRepository
    {
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        Task<Room> GetRoomByIdAsync(int id);
        Task AddRoomAsync(Room room);
        Task UpdateRoomAsync(Room room);
        Task DeleteRoomAsync(Room room);
        Task<bool> SaveChangesAsync();
    }
}
