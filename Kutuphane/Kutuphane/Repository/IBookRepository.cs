using Kutuphane.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kutuphane.Repository
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync(string? titleFilter = null);
        Task<Book?> GetByIdAsync(int id);
        Task<Book> AddAsync(Book book);
        Task<bool> UpdateAsync(Book book);
        Task<bool> DeleteAsync(int id);
    }
}
