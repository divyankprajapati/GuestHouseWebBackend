using AutoMapper;
using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Model.Entity;
using GuestHouseWebProject.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public RoomService(IRoomRepository roomRepository, IMapper mapper)
        {
            _roomRepository = roomRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoomDto>> GetAllRoomsAsync()
        {
            var rooms = await _roomRepository.GetAllRoomsAsync();
            return _mapper.Map<IEnumerable<RoomDto>>(rooms);
        }

        public async Task<RoomDto> GetRoomByIdAsync(int id)
        {
            var room = await _roomRepository.GetRoomByIdAsync(id);
            return room == null ? null : _mapper.Map<RoomDto>(room);
        }

        public async Task<RoomDto> CreateRoomAsync(CreateRoomDto roomDto)
        {
            var room = _mapper.Map<Room>(roomDto);
            await _roomRepository.AddRoomAsync(room);
            await _roomRepository.SaveChangesAsync();
            return _mapper.Map<RoomDto>(room);
        }

        public async Task<bool> UpdateRoomAsync(int id, UpdateRoomDto roomDto)
        {
            var existingRoom = await _roomRepository.GetRoomByIdAsync(id);
            if (existingRoom == null)
                return false;

            _mapper.Map(roomDto, existingRoom);
            await _roomRepository.UpdateRoomAsync(existingRoom);
            return await _roomRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _roomRepository.GetRoomByIdAsync(id);
            if (room == null)
                return false;

            await _roomRepository.DeleteRoomAsync(room);
            return await _roomRepository.SaveChangesAsync();
        }
    }
}
