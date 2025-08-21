namespace GuestHouseWebProject.DTOS
{
    public class UserDto
    {
        public class RegisterDto
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string Role { get; set; } // "User" or "Admin"
        }

        public class LoginDto
        {
            public string NameOrEmail { get; set; }
            public string Password { get; set; }
        }
    }
}
