using System.ComponentModel.DataAnnotations;

namespace FleetMonitor.Api.Models
{
    // Models/User.cs
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // "Admin" o "User"
        //public string? PushToken { get; set; } // Puede ser nulo si el usuario no usa la app móvil

    }
}
