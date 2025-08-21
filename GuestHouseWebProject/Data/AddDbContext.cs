using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Model.Entity;
using GuestHouseWebProject.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using static GuestHouseWebProject.DTOS.UserDto;

namespace GuestHouseWebProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for your entities
        public DbSet<Bed> Beds { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<GuestHouses> GuestHouses { get; set; }
        public DbSet<User> Users { get; set; }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await Users.FirstOrDefaultAsync(u =>
                (u.Email == loginDto.NameOrEmail || u.UserName == loginDto.NameOrEmail)
                && u.Password == loginDto.Password);

            if (user != null)
            {
                return new LoginResponseDto
                {
                    Message = "Login successful",
                    UserName = user.UserName
                };
            }
            return new LoginResponseDto
            {
                Message = "Invalid credentials"
            };
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.GuestHouse)
                .WithMany(g => g.Rooms)
                .HasForeignKey(r => r.GuestHouseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.GuestHouse)
                .WithMany(g => g.Bookings)
                .HasForeignKey(b => b.GuestHouseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bed>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Beds)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Bed)
                .WithMany(bed => bed.Bookings)
                .HasForeignKey(b => b.BedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bed>()
                .HasIndex(b => new { b.RoomId, b.BedNumber })
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .Property(b => b.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
