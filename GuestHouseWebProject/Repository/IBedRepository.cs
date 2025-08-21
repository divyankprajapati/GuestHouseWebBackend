using global::GuestHouseWebProject.Model.Entity;

//using GuestHouseWebProject.Model.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace GuestHouseWebProject.Repository
{
        public interface IBedRepository
        {
            Task<IEnumerable<Bed>> GetAllBedsAsync();
            Task<Bed> GetBedByIdAsync(int id);
            Task AddBedAsync(Bed bed);
            Task UpdateBedAsync(Bed bed);
            Task DeleteBedAsync(Bed bed);
            Task<bool> SaveChangesAsync();
        Task<IEnumerable<Bed>> GetAvailableBedsAsync(int roomId, DateTime startDate, DateTime endDate);
    }

}
