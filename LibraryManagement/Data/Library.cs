using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Data
{
    public class Library
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Address { get; set; }

        public IList<Book> Books { get; set; }
    }
}
