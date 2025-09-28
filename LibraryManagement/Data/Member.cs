using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Data
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        public string? Email { get; set; }

        public DateTime JoinedOn { get; set; }

        public IList<Borrow> Borrows { get; set; }
    }
}
