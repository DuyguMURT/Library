using Kutuphane.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kutuphane.Service
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllAsync(string? titleFilter = null, string? sortBy = null);
        Task<Book?> GetByIdAsync(int id);
        Task<Book> CreateAsync(Book book);
        Task<bool> UpdateAsync(int id, Book book);
        Task<bool> DeleteAsync(int id);
    }
}
