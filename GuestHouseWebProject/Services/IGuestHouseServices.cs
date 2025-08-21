using GuestHouseWebProject.DTOS;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Services
{
    public interface IGuestHouseService
    {
        Task<List<GuestHouseDto>> GetAllAsync();
        Task<GuestHouseDto> GetByIdAsync(int id);
        Task<GuestHouseDto> CreateAsync(CreateGuestHouseDto dto);
        Task<GuestHouseDto> UpdateAsync(int id, UpdateGuestHouseDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
