using GuestHouseWebProject.DTOS;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Services
{
    public interface IBedService
    {
        Task<IEnumerable<BedDto>> GetAllBedsAsync();
        Task<BedDto> GetBedByIdAsync(int id);
        Task<BedDto> CreateBedAsync(CreateBedDto bedDto);
        Task<bool> UpdateBedAsync(int id, UpdateBedDto bedDto);
        Task<bool> DeleteBedAsync(int id);
        Task<IEnumerable<BedDto>> GetAvailableBedsAsync(int roomId, DateTime startDate, DateTime endDate);
    }
}
