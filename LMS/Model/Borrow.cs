using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LMS.Model
{
    public class Borrow
    {
        public int BorrowId { get; set; }
        [Required]
        public DateTime BorrowDate { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int MemberId { get; set; }
        [Required]
        public int BookId { get; set; }
    }
}
