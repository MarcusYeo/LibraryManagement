using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Data
{
    public class Borrow
    {
        public int Id { get; set; }

        [ForeignKey(nameof(BookId))]
        public int BookId { get; set; }
        public Book? Book { get; set; }

        [ForeignKey(nameof(MemberId))]
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        public DateTime? BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public bool IsReturned => ReturnDate.HasValue;
    }
}
