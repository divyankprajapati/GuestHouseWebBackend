using GuestHouseWebProject.Model.Enum;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

using System.Collections.Generic;

namespace GuestHouseWebProject.Model.Entity
{
    public class GuestHouses
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public ICollection<Room> Rooms { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }
}