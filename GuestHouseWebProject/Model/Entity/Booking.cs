using GuestHouseWebProject.Model.Enum;
using GuestHouseWebProject.Model.Entity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GuestHouseWebProject.Migrations;
using GuestHouseWebProject.Models.Entities;


namespace GuestHouseWebProject.Model.Entity
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        // Foreign key to GuestHouse
        [ForeignKey("GuestHouse")]
        public int GuestHouseId { get; set; }
        public virtual GuestHouses GuestHouse { get; set; }

        // Foreign key to Room
        [ForeignKey("Room")]
        public int RoomId { get; set; }
        public virtual Room Room { get; set; }

        // Foreign key to Bed
        [ForeignKey("Bed")]
        public int BedId { get; set; }
        public virtual Bed Bed { get; set; }

        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public BookingStatus Status { get; set; }
        public string? AdminRemarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DecisionDate { get; set; }
        public int UserId { get; internal set; }
        public virtual User User { get; set; } // Add this property to fix the error  
        public int AdminId { get; internal set; }
        public string? Purpose { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
    }
}
