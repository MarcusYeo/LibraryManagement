using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public abstract class BaseLibraryDto
    {
        [Required]
        public string Name { get; set; }
        public string? Address { get; set; }
    }

    public class CreateLibraryDto : BaseLibraryDto { }

    public class UpdateLibraryDto : BaseLibraryDto { }

    public class LibraryDto : BaseLibraryDto
    {
        public int Id { get; set; }
    }
}
