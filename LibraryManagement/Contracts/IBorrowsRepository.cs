using LibraryManagement.Data;

namespace LibraryManagement.Contracts
{
    public interface IBorrowsRepository : IRepository<Borrow>
    {
        Task<List<Borrow>> GetActiveBorrowsAsync();
        Task<List<Borrow>> GetOverdueBorrowsAsync(int days);
        Task<List<Borrow>> GetBorrowsByMemberAsync(int memberId);
        Task<List<Borrow>> GetActiveBorrowsByMemberAsync(int memberId);
        Task<List<Borrow>> GetBorrowsByBookAsync(int bookId);
    }
}
