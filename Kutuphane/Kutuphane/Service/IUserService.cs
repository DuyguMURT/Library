
using Kutuphane.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kutuphane.Service
{
    public interface IUserService
    {
        User? Authenticate(string username, string password);
        Task<User> RegisterAsync(User user, string password);
        Task<string?> LoginAsync(string username, string password); // JWT dönecek
        void AddUser(User user);
        IEnumerable<User> GetAllUsers();
    }
}
