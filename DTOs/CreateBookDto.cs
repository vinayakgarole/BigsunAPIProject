using System.ComponentModel.DataAnnotations;

namespace BigsunAPIProject.DTOs
{
    public class CreateBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(255, ErrorMessage = "Title cannot be longer than 255 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [StringLength(255, ErrorMessage = "Author cannot be longer than 255 characters")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(20, ErrorMessage = "ISBN cannot be longer than 20 characters")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Published year is required")]
        [Range(1000, 9999, ErrorMessage = "Published year must be between 1000 and 9999")]
        public int PublishedYear { get; set; }

        [Required(ErrorMessage = "Available copies is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Available copies cannot be negative")]
        public int AvailableCopies { get; set; } = 1;
    }

    public class BookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public int AvailableCopies { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsAvailable => AvailableCopies > 0;
    }
}
