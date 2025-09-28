using LibraryManagement.Data;

namespace LibraryManagement.Contracts
{
    public interface IMembersRepository : IRepository<Member>
    {
        Task<List<Member>> SearchMembersAsync(string searchTerm);
    }
}
