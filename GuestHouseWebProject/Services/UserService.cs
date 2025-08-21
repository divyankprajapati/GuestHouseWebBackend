using AutoMapper;
using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Enums;
using GuestHouseWebProject.Models.Entities;
using GuestHouseWebProject.Repository;
using GuestHouseWebProject.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static GuestHouseWebProject.DTOS.UserDto;

namespace GuestHouseWebProject.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IMapper mapper, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<string> RegisterAsync(RegisterDto registerDto)
        {
            var user = new User
            {
                UserName = registerDto.Name,
                Email = registerDto.Email,
                Password = new PasswordHasher<User>().HashPassword(null, registerDto.Password),
                role = Enum.TryParse(registerDto.Role, ignoreCase: true, out Roles parsedRole)
                        ? parsedRole
                        : throw new ArgumentException("Invalid role provided")

            };

            await _userRepository.AddUserAsync(user);
            var success = await _userRepository.SaveChangesAsync();

            return success ? "User registered successfully" : "Failed to register user";
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetUserByEmailOrNameAsync(loginDto.NameOrEmail);
            if (user != null)
            {
                var passwordHasher = new PasswordHasher<User>();
                var result = passwordHasher.VerifyHashedPassword(user, user.Password, loginDto.Password);
                if (result == PasswordVerificationResult.Success)
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new[]
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                            new Claim(ClaimTypes.Name, user.UserName),
                            new Claim(ClaimTypes.Role, user.role.ToString())
                        }),
                        Expires = DateTime.UtcNow.AddHours(1),
                        Issuer = _configuration["Jwt:Issuer"],
                        Audience = _configuration["Jwt:Audience"],
                        SigningCredentials = new SigningCredentials(
                            new SymmetricSecurityKey(key),
                            SecurityAlgorithms.HmacSha256Signature)
                    };

                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    var tokenString = tokenHandler.WriteToken(token);

                    // Fix: Return a LoginResponseDto instead of a string
                    return new LoginResponseDto
                    {
                        Token = tokenString,
                        UserName = user.UserName,
                        Role = user.role.ToString()
                    };
                }
            }

            // Fix: Return a LoginResponseDto indicating failure
            return new LoginResponseDto
            {
                Token = null,
                UserName = null,
                Role = null,
                ErrorMessage = "Invalid login credentials"
            };
        }
    }

}