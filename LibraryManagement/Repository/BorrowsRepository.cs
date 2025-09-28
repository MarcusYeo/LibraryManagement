using LibraryManagement.Contracts;
using LibraryManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repository
{
    public class BorrowsRepository : Repository<Borrow>, IBorrowsRepository
    {
        private readonly LibraryDbContext _context;
        public BorrowsRepository(LibraryDbContext context) : base(context)
        {
            this._context = context;
        }

        public async Task<List<Borrow>> GetActiveBorrowsAsync()
        {
            return await _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.Member)
                .Where(b => b.BorrowDate != null)
                .ToListAsync();
        }

        public async Task<List<Borrow>> GetOverdueBorrowsAsync(int days)
        {
            var overdueDate = DateTime.UtcNow.AddDays(-days);
            return await _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.Member)
                .Where(b => b.BorrowDate != null && b.ReturnDate == null && b.BorrowDate < overdueDate)
                .ToListAsync();
        }

        public async Task<List<Borrow>> GetBorrowsByMemberAsync(int memberId)
        {
            return await _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.Member)
                .Where(b => b.MemberId == memberId)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }

        public async Task<List<Borrow>> GetActiveBorrowsByMemberAsync(int memberId)
        {
            return await _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.Member)
                .Where(b => b.MemberId == memberId && b.ReturnDate == null)
                .ToListAsync();
        }

        public async Task<List<Borrow>> GetBorrowsByBookAsync(int bookId)
        {
            return await _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.Member)
                .Where(b => b.BookId == bookId)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }
    }
}
