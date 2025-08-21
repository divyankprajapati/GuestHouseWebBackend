using AutoMapper;
using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Model.Entity;
using GuestHouseWebProject.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Services
{
    public class GuestHouseService : IGuestHouseService
    {
        private readonly IGuestHouseRepository _repository;
        private readonly IMapper _mapper;

        public GuestHouseService(IGuestHouseRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GuestHouseDto>> GetAllAsync()
        {
            var guestHouses = await _repository.GetAllAsync();
            return _mapper.Map<List<GuestHouseDto>>(guestHouses);
        }

        public async Task<GuestHouseDto> GetByIdAsync(int id)
        {
            var guestHouse = await _repository.GetByIdAsync(id);
            return guestHouse == null ? null : _mapper.Map<GuestHouseDto>(guestHouse);
        }

        public async Task<GuestHouseDto> CreateAsync(CreateGuestHouseDto dto)
        {
            var guestHouse = _mapper.Map<GuestHouses>(dto);
            var created = await _repository.AddAsync(guestHouse);
            return _mapper.Map<GuestHouseDto>(created);
        }

        public async Task<GuestHouseDto> UpdateAsync(int id, UpdateGuestHouseDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return null;

            _mapper.Map(dto, existing);
            var updated = await _repository.UpdateAsync(existing);
            return _mapper.Map<GuestHouseDto>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
