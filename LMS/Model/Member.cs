using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LMS.Model
{
    public class Member
    {
        public int MemberId { get; set; }
        [Required]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        [Required]
        public DateTime JoinDate { get; set; }
        public bool IsActive { get; set; } 
    }
}
