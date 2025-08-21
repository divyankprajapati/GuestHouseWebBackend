using AutoMapper;
using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Model.Entity;
using GuestHouseWebProject.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Services
{
    public class BedService : IBedService
    {
        private readonly IBedRepository _bedRepository;
        private readonly IMapper _mapper;

        public BedService(IBedRepository bedRepository, IMapper mapper)
        {
            _bedRepository = bedRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BedDto>> GetAllBedsAsync()
        {
            var beds = await _bedRepository.GetAllBedsAsync();
            return _mapper.Map<IEnumerable<BedDto>>(beds);
        }

        public async Task<BedDto> GetBedByIdAsync(int id)
        {
            var bed = await _bedRepository.GetBedByIdAsync(id);
            return bed == null ? null : _mapper.Map<BedDto>(bed);
        }

        public async Task<BedDto> CreateBedAsync(CreateBedDto bedDto)
        {
            var bed = _mapper.Map<Bed>(bedDto);
            await _bedRepository.AddBedAsync(bed);
            await _bedRepository.SaveChangesAsync();
            return _mapper.Map<BedDto>(bed);
        }

        public async Task<bool> UpdateBedAsync(int id, UpdateBedDto bedDto)
        {
            var existingBed = await _bedRepository.GetBedByIdAsync(id);
            if (existingBed == null) return false;

            _mapper.Map(bedDto, existingBed);
            await _bedRepository.UpdateBedAsync(existingBed);
            return await _bedRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteBedAsync(int id)
        {
            var bed = await _bedRepository.GetBedByIdAsync(id);
            if (bed == null) return false;

            await _bedRepository.DeleteBedAsync(bed);
            return await _bedRepository.SaveChangesAsync();
        }
        public async Task<IEnumerable<BedDto>> GetAvailableBedsAsync(int roomId, DateTime startDate, DateTime endDate)
        {
            var availableBeds = await _bedRepository.GetAvailableBedsAsync(roomId, startDate, endDate);
            return _mapper.Map<IEnumerable<BedDto>>(availableBeds);
        }
    }
}
