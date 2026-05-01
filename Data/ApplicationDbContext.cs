using FleetMonitor.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetMonitor.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<SensorData> SensorData { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<FuelAlert> FuelAlerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configurar datos iniciales (seeding)
            //modelBuilder.Entity<User>().HasData(
            //    new User { UserId = 1, Username = "admin", PasswordHash = "admin_password", Role = "Admin" }, // En un caso real, esto sería un hash
            //    new User { UserId = 2, Username = "user", PasswordHash = "user_password", Role = "User" }
            //);

            // Contraseñas hasheadas generadas en el paso anterior
            var adminPasswordHash = "$2a$12$DUKGi.DzfNAX58j1bGHoK.hcIBJrUZgekfkiKUb62RjlPZbxAu8lO"; // <-- PEGA TU HASH DE ADMIN AQUÍ
            var userPasswordHash = "$2a$12$6PLJVFvqRttb5jJOz9oNQOXOIr0D6G06EZq5X9gFR96uVr7s8M9Xm";  // <-- PEGA TU HASH DE USUARIO AQUÍ

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = adminPasswordHash, Role = "Admin" },
                new User { UserId = 2, Username = "user", PasswordHash = userPasswordHash, Role = "User" }
            );

            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle { VehicleId = 1, DeviceId = "DEV-2024-AB12", LicensePlate = "ABC-123", Model = "Toyota Hilux", AvgFuelConsumptionLph = 6.5m }
            );
        }
    }

}
