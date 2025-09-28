using LibraryManagement.Data;
using LibraryManagement.Models;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.Mapper
{
    [Mapper]
    public partial class LibraryMapper
    {
        // Book
        public partial Book CreateBookDtoToBook(CreateBookDto dto);
        public partial BookDto BookToBookDto(Book entity);
        public partial List<BookDto> ListBookToListBookDto(List<Book> entities);
        public partial void UpdateBookDtoToBook(UpdateBookDto dto, Book entity);

        // Member
        public partial Member CreateMemberDtoToMember(CreateMemberDto dto);
        public partial MemberDto MemberToMemberDto(Member entity);
        public partial List<MemberDto> ListMemberToListMemberDto(List<Member> entities);
        public partial void UpdateMemberDtoToMember(UpdateMemberDto dto, Member entity);

        // Library
        public partial Library CreateLibraryDtoToLibrary(CreateLibraryDto dto);
        public partial LibraryDto LibraryToLibraryDto(Library entity);
        public partial List<LibraryDto> ListLibraryToListLibraryDto(List<Library> entities);
        public partial void UpdateLibraryDtoToLibrary(UpdateLibraryDto dto, Library entity);

        // Borrow
        public partial Borrow CreateBorrow(CreateBorrowDto dto);
        public partial BorrowDto BorrowToBorrowDto(Borrow entity);
        public partial List<BorrowDto> ListBorrowToListBorrowDto(List<Borrow> entities);
        public partial void UpdateBorrowFromBorrowDto(UpdateBorrowDto dto, Borrow entity);
    }
}
