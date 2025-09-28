using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public abstract class BaseBorrowDto
    {
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }
        [Range(1, int.MaxValue)]
        public int MemberId { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }

    public class CreateBorrowDto : BaseBorrowDto { }

    public class UpdateBorrowDto : BaseBorrowDto { }

    public class BorrowDto : BaseBorrowDto
    {
        public int Id { get; set; }
        public bool IsReturned { get; set; }
    }
}
