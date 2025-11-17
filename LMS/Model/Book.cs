using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LMS.Model
{
    public class Book
    {
        public int BookId { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        [Required]
        public string Category { get; set; } = string.Empty;
        [Required]
        public int CopiesAvailable { get; set; }
        [Required]
        public int PublishedYear { get; set; }
        public bool Status { get; set; }

    }
}
