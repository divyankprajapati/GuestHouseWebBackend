namespace GuestHouseWebProject.DTOS
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public string Role { get; set; }
        public string UserName { get; set; }
        public string ErrorMessage { get; set; }
        public string Message { get; set; } // Added property to fix CS0117  
    }

}
