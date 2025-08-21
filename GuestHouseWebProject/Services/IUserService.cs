using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Models.Entities;
using System.Threading.Tasks;
using static GuestHouseWebProject.DTOS.UserDto;

namespace GuestHouseWebProject.Services
{
    public interface IUserService
    {
        Task<string> RegisterAsync(UserDto.RegisterDto registerDto);
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);

    }
}
