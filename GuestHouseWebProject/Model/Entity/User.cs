
using System.ComponentModel.DataAnnotations;
using GuestHouseWebProject.Enums;
namespace GuestHouseWebProject.Models.Entities
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        [Required]
        public string UserName { get; set; } 
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public Roles role { get; set; } = Roles.User;
    }
}