using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Data
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        public string Isbn { get; set; }

        public int? PublishedYear { get; set; }

        [ForeignKey(nameof(LibraryId))]
        public int LibraryId { get; set; }
        public Library Library { get; set; }

        public IList<Borrow> Borrows { get; set; }
    }
}
