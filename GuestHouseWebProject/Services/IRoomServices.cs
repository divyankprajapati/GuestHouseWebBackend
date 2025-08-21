using GuestHouseWebProject.DTOS;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomDto>> GetAllRoomsAsync();
        Task<RoomDto> GetRoomByIdAsync(int id);
        Task<RoomDto> CreateRoomAsync(CreateRoomDto roomDto);
        Task<bool> UpdateRoomAsync(int id, UpdateRoomDto roomDto);
        Task<bool> DeleteRoomAsync(int id);
    }
}
