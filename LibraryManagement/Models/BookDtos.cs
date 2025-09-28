using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public abstract class BaseBookDto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        public string Isbn { get; set; }
        public int? PublishedYear { get; set; }
        [Range(1, int.MaxValue)]
        public int LibraryId { get; set; }
    }

    public class CreateBookDto : BaseBookDto { }

    public class UpdateBookDto : BaseBookDto { }

    public class BookDto : BaseBookDto
    {
        public int Id { get; set; }
    }
}
