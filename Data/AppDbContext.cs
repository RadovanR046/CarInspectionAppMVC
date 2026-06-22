using CarInspectionApp.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CarInspectionApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<CarModel> CarModels { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Station> Stations { get; set; }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Worker)
                .WithMany(w => w.Appointments)
                .HasForeignKey(a => a.WorkerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Vehicle)
                .WithMany(v => v.Appointments)
                .HasForeignKey(a => a.VehicleId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.TimeSlot)
                .WithOne(t => t.Appointment)
                .HasForeignKey<Appointment>(a => a.TimeSlotId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Brand>().HasData(
                new Brand { BrandId = 1, BrandName = "BMW" },
                new Brand { BrandId = 2, BrandName = "Mercedes" },
                new Brand { BrandId = 3, BrandName = "Audi" },
                new Brand { BrandId = 4, BrandName = "Volkswagen" },
                new Brand { BrandId = 5, BrandName = "Porsche" }
            );

            modelBuilder.Entity<City>().HasData(
                new City { CityId = 1, Name = "Podgorica" },
                new City { CityId = 2, Name = "Bar" },
                new City { CityId = 3, Name = "Nikšić" },
                new City { CityId = 4, Name = "Kotor" },
                new City { CityId = 5, Name = "Cetinje" },
                new City { CityId = 6, Name = "Danilovgrad" },
                new City { CityId = 7, Name = "Mojkovac" }
            );

            modelBuilder.Entity<CarModel>().HasData(
                // BMW
                new CarModel { CarModelId = 1, BrandId = 1, ModelName = "320D" },
                new CarModel { CarModelId = 2, BrandId = 1, ModelName = "530I" },
                new CarModel { CarModelId = 3, BrandId = 1, ModelName = "M4" },

                // Mercedes
                new CarModel { CarModelId = 4, BrandId = 2, ModelName = "C220CDI" },
                new CarModel { CarModelId = 5, BrandId = 2, ModelName = "C63 AMG" },
                new CarModel { CarModelId = 6, BrandId = 2, ModelName = "SLK200" },

                // Audi
                new CarModel { CarModelId = 7, BrandId = 3, ModelName = "A4" },
                new CarModel { CarModelId = 8, BrandId = 3, ModelName = "S3" },
                new CarModel { CarModelId = 9, BrandId = 3, ModelName = "RS6" },

                // Volkswagen
                new CarModel { CarModelId = 10, BrandId = 4, ModelName = "Golf" },
                new CarModel { CarModelId = 11, BrandId = 4, ModelName = "Arteon" },
                new CarModel { CarModelId = 12, BrandId = 4, ModelName = "Scirocco" },

                // Porsche
                new CarModel { CarModelId = 13, BrandId = 5, ModelName = "911 GT3 RS" },
                new CarModel { CarModelId = 14, BrandId = 5, ModelName = "Panamera 4S" },
                new CarModel { CarModelId = 15, BrandId = 5, ModelName = "Cayman RS" }
            );

            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    AdminId = 1,
                    Name = "Admin",
                    Email = "admin@carinspection.com",
                    Password = "admin123",
                    PhoneNumber = "+38267111111"
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Name = "User",
                    Email = "user@carinspection.com",
                    Password = "user123",
                    PhoneNumber = "+38267222222"
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
