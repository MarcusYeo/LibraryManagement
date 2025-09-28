using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public abstract class BaseMemberDto
    {
        [Required]
        public string FullName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public DateTime? JoinedOn { get; set; }
    }

    public class CreateMemberDto : BaseMemberDto { }

    public class UpdateMemberDto : BaseMemberDto { }

    public class MemberDto : BaseMemberDto
    {
        public int Id { get; set; }
    }
}
