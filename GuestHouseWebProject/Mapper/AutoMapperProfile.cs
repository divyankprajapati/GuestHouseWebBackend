using AutoMapper;
using GuestHouseWebProject.Model.Entity;
using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.DTOS.GuestHouseBookingApplication.Models.DTOs;
using GuestHouseWebProject.Models.Entities;

namespace GuestHouseWebProject.Mappers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // GuestHouse
            CreateMap<GuestHouses, GuestHouseDto>().ReverseMap();
            CreateMap<CreateGuestHouseDto, GuestHouses>();
            CreateMap<UpdateGuestHouseDto, GuestHouses>();

            // Room
            CreateMap<Room, RoomDto>().ReverseMap();
            CreateMap<CreateRoomDto, Room>();
            CreateMap<UpdateRoomDto, Room>();

            // Bed
            CreateMap<Bed, BedDto>().ReverseMap();
            CreateMap<CreateBedDto, Bed>();
            CreateMap<UpdateBedDto, Bed>();

            // Booking
            CreateMap<Booking, BookingResponseDto>()
                .ForMember(dest => dest.BedNumber, opt => opt.MapFrom(src => src.Bed.BedNumber))
                .ForMember(dest => dest.GuestHouseName, opt => opt.MapFrom(src => src.GuestHouse.Name))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User.UserName)); // Corrected mapping for UserFullName
            CreateMap<BookingRequestDto, Booking>();

            // User
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserDto, User>();
        }
    }
}
