using LibraryManagement.Contracts;
using LibraryManagement.Data;

namespace LibraryManagement.Repository
{
    public class LibrariesRepository : Repository<Library>, ILibrariesRepository
    {
        public LibrariesRepository(LibraryDbContext context) : base(context)
        {
        }
    }
}
