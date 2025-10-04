using System.ComponentModel.DataAnnotations;

namespace BigsunAPIProject.DTOs
{
    public class BorrowBookDto
    {
        [Required(ErrorMessage = "Member ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Member ID must be greater than 0")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Book ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Book ID must be greater than 0")]
        public int BookId { get; set; }
    }

    public class ReturnBookDto
    {
        [Required(ErrorMessage = "Borrow ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Borrow ID must be greater than 0")]
        public int BorrowId { get; set; }
    }

    public class BorrowRecordDto
    {
        public int BorrowId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsOverdue => !IsReturned && DueDate < DateTime.UtcNow;
    }
}
