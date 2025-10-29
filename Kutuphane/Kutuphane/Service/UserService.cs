using Kutuphane.Models;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane.Service
{
    public class UserService : IUserService
    {
        private static List<User> _users = new List<User>();
        private readonly string _secretKey;

        public UserService(string secretKey)
        {
            _secretKey = secretKey;
        }

        // Kullanıcı doğrulama ve JWT üretme
        public User? Authenticate(string username, string password)
        {
            var user = _users.SingleOrDefault(u => u.Username == username);
            if (user == null || user.PasswordHash != password)
                return null;

            user.Token = GenerateJwtToken(user);
            return user;
        }

        public async Task<User> RegisterAsync(User user, string password)
        {
            user.Id = _users.Count + 1;
            user.PasswordHash = password; // Basit: gerçek hayatta hash kullanılmalı
            user.Role = "User";
            _users.Add(user);
            return await Task.FromResult(user);
        }

        public async Task<string?> LoginAsync(string username, string password)
        {
            var user = _users.SingleOrDefault(u => u.Username == username && u.PasswordHash == password);
            if (user == null)
                return await Task.FromResult<string?>(null);

            var token = GenerateJwtToken(user);
            user.Token = token;
            return await Task.FromResult(token);
        }

        public void AddUser(User user)
        {
            user.Id = _users.Count + 1;
            _users.Add(user);
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _users;
        }

        // JWT Token üretme
        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
