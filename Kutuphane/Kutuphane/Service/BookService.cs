
using Kutuphane.Models;
using Kutuphane.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Kutuphane.Service
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;
        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Book>> GetAllAsync(string? titleFilter = null, string? sortBy = null)
        {
            try
            {
                var books = await _repo.GetAllAsync(titleFilter);

                if (!string.IsNullOrEmpty(sortBy))
                {
                    books = sortBy.ToLower() switch
                    {
                        "sayfasayisi" => books.OrderBy(b => b.PageCount),
                        "yayintarihi" => books.OrderBy(b => b.PublishDate),
                        _ => books
                    };
                }

                return books;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllAsync hatası: {ex.Message}");
                throw;
            }
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            try
            {
                return await _repo.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetByIdAsync hatası: {ex.Message}");
                throw;
            }
        }

        public async Task<Book> CreateAsync(Book book)
        {
            try
            {
                if (book.PageCount <= 0)
                    throw new ArgumentException("Sayfa sayısı sıfırdan büyük olmalı.");

                if (book.PublishDate > DateTime.Now)
                    throw new ArgumentException("Yayın tarihi gelecekten olamaz.");


                if (string.IsNullOrWhiteSpace(book.ISBN))
                    throw new ArgumentException("ISBN boş olamaz.");

                var existing = await _repo.GetAllAsync();
                foreach (var b in existing)
                {
                    if (b.Title == book.Title && b.Author == book.Author)
                        throw new Exception("Aynı kitap zaten var.");
                }

                return await _repo.AddAsync(book);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateAsync hatası: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, Book book)
        {
            try
            {
                if (book.PageCount <= 0)
                    throw new ArgumentException("Sayfa sayısı sıfırdan büyük olmalı.");

                if (book.PublishDate > DateTime.Now)
                    throw new ArgumentException("Yayın tarihi gelecekten olamaz.");


                if (string.IsNullOrWhiteSpace(book.ISBN))
                    throw new ArgumentException("ISBN boş olamaz.");

                book.Id = id;
                return await _repo.UpdateAsync(book);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateAsync hatası: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                return await _repo.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteAsync hatası: {ex.Message}");
                throw;
            }
        }
    }
}
