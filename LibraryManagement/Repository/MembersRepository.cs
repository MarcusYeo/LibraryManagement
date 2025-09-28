using LibraryManagement.Contracts;
using LibraryManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repository
{
    public class MembersRepository : Repository<Member>, IMembersRepository
    {
        private readonly LibraryDbContext _context;
        public MembersRepository(LibraryDbContext context) : base(context)
        {
            this._context = context;
        }

        public async Task<List<Member>> SearchMembersAsync(string searchTerm)
        {
            return await _context.Members
                .Where(m => m.FullName.Contains(searchTerm) ||
                           m.Email.Contains(searchTerm))
                .ToListAsync();
        }
    }
}
