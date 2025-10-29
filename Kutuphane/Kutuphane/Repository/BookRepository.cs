using Kutuphane.Models;
using Kutuphane.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kutuphane.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _ctx;
        public BookRepository(LibraryContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<IEnumerable<Book>> GetAllAsync(string? titleFilter = null)
        {
            var query = _ctx.Books.AsQueryable();
            if (!string.IsNullOrWhiteSpace(titleFilter))
                query = query.Where(b => b.Title.Contains(titleFilter));
            return await query.ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _ctx.Books.FindAsync(id);
        }

        public async Task<Book> AddAsync(Book book)
        {
            _ctx.Books.Add(book);
            await _ctx.SaveChangesAsync();
            return book;
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            var existing = await _ctx.Books.FindAsync(book.Id);
            if (existing == null) return false;

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.PublishDate = book.PublishDate;
            existing.Publisher = book.Publisher;
            existing.PageCount = book.PageCount;
            existing.Genre = book.Genre;
            existing.Language = book.Language;
            existing.Description = book.Description;
            existing.ISBN = book.ISBN;
            existing.IsAvailable = book.IsAvailable;

            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _ctx.Books.FindAsync(id);
            if (existing == null) return false;
            _ctx.Books.Remove(existing);
            await _ctx.SaveChangesAsync();
            return true;
        }
    }
}
