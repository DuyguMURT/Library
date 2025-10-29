using Kutuphane.Service;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;


namespace Kutuphane.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // Token için de geçici kullanılıyor
        public string Role { get; set; } = "User"; // opsiyonel rol
        public string? Token { get; set; }
    }
}
