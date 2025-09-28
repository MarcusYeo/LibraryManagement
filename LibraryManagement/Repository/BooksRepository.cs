using LibraryManagement.Contracts;
using LibraryManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repository
{
    public class BooksRepository : Repository<Book>, IBooksRepository
    {
        private readonly LibraryDbContext _context;
        public BooksRepository(LibraryDbContext context) : base(context)
        {
            this._context = context;
        }

        public async Task<List<Book>> SearchBooksAsync(string searchTerm)
        {
            return await _context.Books
                .Where(b => b.Title.Contains(searchTerm) ||
                           b.Author.Contains(searchTerm))
                .Include(b => b.Library)
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooksByLibraryAsync(int libraryId)
        {
            return await _context.Books
                .Where(b => b.LibraryId == libraryId)
                .Include(b => b.Library)
                .ToListAsync();
        }

        public async Task<List<Book>> GetAvailableBooksAsync()
        {
            var borrowedBookIds = await _context.Borrows
                .Where(b => b.BorrowDate == null)
                .Select(b => b.BookId)
                .ToListAsync();

            return await _context.Books
                .Where(b => !borrowedBookIds.Contains(b.Id))
                .Include(b => b.Library)
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooksByAuthorAsync(string author)
        {
            return await _context.Books
                .Where(b => b.Author.Contains(author))
                .Include(b => b.Library)
                .ToListAsync();
        }
    }
}
