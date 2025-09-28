using LibraryManagement.Data;

namespace LibraryManagement.Contracts
{
    public interface IBooksRepository : IRepository<Book>
    {
        Task<List<Book>> SearchBooksAsync(string searchTerm);
        Task<List<Book>> GetBooksByLibraryAsync(int libraryId);
        Task<List<Book>> GetAvailableBooksAsync();
        Task<List<Book>> GetBooksByAuthorAsync(string author);
    }

}